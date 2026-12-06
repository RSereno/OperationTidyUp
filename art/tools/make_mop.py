# builds low-poly mop models as .glb (handle along +Y, head at the bottom, y = 0 .. 1.45)
import json, struct, math, numpy as np

def hexc(h):
    h = h.lstrip('#'); return [int(h[i:i+2], 16) / 255 for i in (0, 2, 4)]

class Mesh:
    def __init__(self): self.prims = {}      # material name -> (pos list, nrm list, idx list)
    def tri(self, mat, a, b, c):
        a, b, c = map(np.array, (a, b, c))
        n = np.cross(b - a, c - a); l = np.linalg.norm(n)
        if l < 1e-9: return
        n = n / l
        p = self.prims.setdefault(mat, ([], [], []))
        base = len(p[0])
        for v in (a, b, c): p[0].append(v); p[1].append(n)
        p[2].extend([base, base + 1, base + 2])
    def quad(self, mat, a, b, c, d): self.tri(mat, a, b, c); self.tri(mat, a, c, d)
    def frustum(self, mat, c, rb, rt, h, segs=8, off_top=(0, 0)):
        """round frustum standing on y=c.y, radius rb (bottom) rt (top); top centre shifted by off_top (x,z)"""
        ring = lambda r, y, o: [(c[0] + o[0] + r * math.cos(2 * math.pi * i / segs), y, c[2] + o[1] + r * math.sin(2 * math.pi * i / segs)) for i in range(segs)]
        bot = ring(rb, c[1], (0, 0)); top = ring(rt, c[1] + h, off_top)
        for i in range(segs):
            j = (i + 1) % segs
            self.quad(mat, bot[j], bot[i], top[i], top[j])
        tc = (c[0] + off_top[0], c[1] + h, c[2] + off_top[1]); bc = (c[0], c[1], c[2])
        for i in range(segs):
            j = (i + 1) % segs
            self.tri(mat, tc, top[j], top[i]); self.tri(mat, bc, bot[i], bot[j])
    def box(self, mat, c, s):
        x, y, z = c; hx, hy, hz = s[0] / 2, s[1] / 2, s[2] / 2
        p = [(x + sx * hx, y + sy * hy, z + sz * hz) for sx in (-1, 1) for sy in (-1, 1) for sz in (-1, 1)]
        idx = lambda sx, sy, sz: p[(sx > 0) * 4 + (sy > 0) * 2 + (sz > 0)]
        self.quad(mat, idx(1, -1, 1), idx(1, -1, -1), idx(1, 1, -1), idx(1, 1, 1))     # +x
        self.quad(mat, idx(-1, -1, -1), idx(-1, -1, 1), idx(-1, 1, 1), idx(-1, 1, -1)) # -x
        self.quad(mat, idx(-1, 1, 1), idx(1, 1, 1), idx(1, 1, -1), idx(-1, 1, -1))     # +y
        self.quad(mat, idx(-1, -1, -1), idx(1, -1, -1), idx(1, -1, 1), idx(-1, -1, 1)) # -y
        self.quad(mat, idx(-1, -1, 1), idx(1, -1, 1), idx(1, 1, 1), idx(-1, 1, 1))     # +z
        self.quad(mat, idx(1, -1, -1), idx(-1, -1, -1), idx(-1, 1, -1), idx(1, 1, -1)) # -z
    def strand(self, mat, x, ytop, ybot, wt, wb, dt, db, xo, zo):
        """a tapered flat strand: top (wt x dt) at ytop, bottom (wb x db) at ybot shifted by xo,zo"""
        t = [(x - wt / 2, ytop, -dt / 2), (x + wt / 2, ytop, -dt / 2), (x + wt / 2, ytop, dt / 2), (x - wt / 2, ytop, dt / 2)]
        b = [(x + xo - wb / 2, ybot, zo - db / 2), (x + xo + wb / 2, ybot, zo - db / 2), (x + xo + wb / 2, ybot, zo + db / 2), (x + xo - wb / 2, ybot, zo + db / 2)]
        self.quad(mat, t[3], t[2], t[1], t[0]); self.quad(mat, b[0], b[1], b[2], b[3])
        for i in range(4):
            j = (i + 1) % 4
            self.quad(mat, t[i], t[j], b[j], b[i])

def build(wood, grip, strandA, strandB, clamp='#8e90a8', clampHi='#b4b6ca', fluffy=False):
    m = Mesh()
    # handle, grip, cap
    m.frustum('wood', (0, 0.34, 0), 0.022, 0.022, 1.06, 8)
    m.frustum('grip', (0, 0.98, 0), 0.030, 0.030, 0.30, 8)
    m.frustum('grip', (0, 1.28, 0), 0.030, 0.018, 0.04, 8)
    m.frustum('grip', (0, 1.32, 0), 0.034, 0.034, 0.045, 8)           # knob base
    m.frustum('grip', (0, 1.365, 0), 0.034, 0.012, 0.085, 8)          # knob top
    # clamp and head band
    m.box('clamp', (0, 0.32, 0), (0.30, 0.07, 0.12))
    m.box('clampHi', (0, 0.365, 0), (0.30, 0.025, 0.12))
    m.box('clamp', (0, 0.275, 0), (0.12, 0.05, 0.10))
    # strands (two rows, alternating colours), each tapered and flaring out
    n = 9; w = 0.036 if not fluffy else 0.044
    for row, z in enumerate((-0.03, 0.03)):
        for i in range(n):
            k = i - (n - 1) / 2
            x = k * (0.30 - 0.04) / (n - 1)
            mat = 'sA' if (i + row) % 2 == 0 else 'sB'
            ybot = 0.01 + (0.02 if (i + row) % 2 else 0.0) + (0.02 if fluffy and i % 3 == 0 else 0)
            m.strand(mat, x, 0.29, ybot, w, w * (1.25 if fluffy else 1.1), 0.05, 0.05, k * 0.022, z * (1.4 + abs(k) * 0.08))
    mats = {'wood': hexc(wood), 'grip': hexc(grip), 'clamp': hexc(clamp), 'clampHi': hexc(clampHi), 'sA': hexc(strandA), 'sB': hexc(strandB)}
    return m, mats

def write_glb(path, mesh, mats, name):
    bin_data = bytearray(); views = []; accs = []; prims = []; materials = []; mi = {}
    for mname, (pos, nrm, idx) in mesh.prims.items():
        pos = np.array(pos, dtype=np.float32); nrm = np.array(nrm, dtype=np.float32); idx = np.array(idx, dtype=np.uint16)
        def add(arr, target):
            while len(bin_data) % 4: bin_data.append(0)
            off = len(bin_data); bin_data.extend(arr.tobytes())
            views.append({"buffer": 0, "byteOffset": off, "byteLength": arr.nbytes, "target": target}); return len(views) - 1
        vp = add(pos, 34962); vn = add(nrm, 34962); vi = add(idx, 34963)
        accs.append({"bufferView": vp, "componentType": 5126, "count": len(pos), "type": "VEC3", "min": pos.min(0).tolist(), "max": pos.max(0).tolist()}); a_pos = len(accs) - 1
        accs.append({"bufferView": vn, "componentType": 5126, "count": len(nrm), "type": "VEC3"}); a_n = len(accs) - 1
        accs.append({"bufferView": vi, "componentType": 5123, "count": len(idx), "type": "SCALAR"}); a_i = len(accs) - 1
        c = mats[mname]
        materials.append({"name": mname, "pbrMetallicRoughness": {"baseColorFactor": c + [1.0], "metallicFactor": 0.0, "roughnessFactor": 0.75}})
        prims.append({"attributes": {"POSITION": a_pos, "NORMAL": a_n}, "indices": a_i, "material": len(materials) - 1})
    g = {"asset": {"version": "2.0", "generator": "make_mop.py"}, "scene": 0, "scenes": [{"nodes": [0]}],
         "nodes": [{"name": name, "mesh": 0}], "meshes": [{"name": name, "primitives": prims}], "materials": materials,
         "buffers": [{"byteLength": len(bin_data)}], "bufferViews": views, "accessors": accs}
    js = json.dumps(g, separators=(',', ':')).encode()
    while len(js) % 4: js += b' '
    while len(bin_data) % 4: bin_data.append(0)
    total = 12 + 8 + len(js) + 8 + len(bin_data)
    with open(path, 'wb') as f:
        f.write(struct.pack('<III', 0x46546C67, 2, total))
        f.write(struct.pack('<II', len(js), 0x4E4F534A)); f.write(js)
        f.write(struct.pack('<II', len(bin_data), 0x004E4942)); f.write(bin_data)
    tri = sum(len(p[2]) for p in mesh.prims.values()) // 3
    print(path, total, 'bytes', tri, 'triangles')

out = '/home/claude/godot/OperationTidyUp/art/tools/'
m, mats = build('#c98a3d', '#e0384f', '#f6f1e7', '#d9d2c4')
write_glb(out + 'mop.glb', m, mats, 'Mop')
m, mats = build('#19c8a0', '#f59f1c', '#8fd0ff', '#5aa8ff', fluffy=True)
write_glb(out + 'mop2.glb', m, mats, 'MopSuper')
