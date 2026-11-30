using Godot;
using System;
using System.Collections.Generic;

// English + European Portuguese strings (same text as the HTML prototype).
public static class Loc
{
    public static string Lang = "en";
    public static event Action Changed;

    static readonly Dictionary<string, string> En = new Dictionary<string, string>
    {
        ["title"] = "Operation Tidy-Up: Mission Poop-astrophe",
        ["hud_title"] = "Operation Tidy-Up\nLevel 1 · The Living Room",
        ["cleaned"] = "Cleaned {n} / {t}", ["music_on"] = "Music: on", ["music_off"] = "Music: off", ["sfx_on"] = "Sound effects: on", ["sfx_off"] = "Sound effects: off", ["snd_on"] = "Sound: on (M)", ["snd_off"] = "Sound: off (M)",
        ["banner"] = "BUBA PANICS!",
        ["tool1"] = "1 · Shovel", ["tool2"] = "2 · Mop", ["tool3"] = "3 · Scraper", ["tool4"] = "4 · Spray",
        ["b_drop"] = "DROP", ["drop_hint"] = " · SPACE puts it down", ["drop_hint_touch"] = " · tap to put it down", ["dropped_choice"] = "Dropped the {c} poop. Pick it up again later!",
        ["shop_locked"] = "reach level {n}", ["shop_new"] = "New items are available in the shop!",
        ["menu_shop"] = "Shop", ["shop_title"] = "Shop · {n} coins", ["shop_owned"] = "OWNED", ["coins_word"] = "coins",
        ["coins_hud"] = "Coins: {n}", ["coins_run"] = "+{n} coins this level (total {t})",
        ["item_shovel2"] = "Wide shovel", ["item_shovel2_d"] = "Carry 2 poops of the same colour at once.",
        ["item_shovel3"] = "Giant shovel", ["item_shovel3_d"] = "Carry 3 at once. Needs the wide shovel. Heavy!",
        ["pr_stack"] = "grab another {c}", ["stacked"] = "{n}/{m} {c} poops on the shovel. Grab another or dump them!",
        ["item_bucket"] = "Big bucket", ["item_bucket_d"] = "The mop water lasts almost twice as long.",
        ["item_mop2"] = "Super-absorbent mop", ["item_mop2_d"] = "Puddles shrink much faster when you mop.",
        ["item_hose"] = "Mini pressure hose", ["item_hose_d"] = "Dried mess comes off 2.5x faster with the scraper.",
        ["item_treat"] = "Bribe treat", ["item_treat_d"] = "Buba is distracted and runs 30% slower when he panics.",
        ["item_tongs"] = "Lead tongs", ["item_tongs_d"] = "Radioactive pulses no longer zap you.", ["tongs_safe"] = "The lead tongs shrug off the pulse.",
        ["item_slippers"] = "Non-slip slippers", ["item_slippers_d"] = "No more slipping on puddles and squished poop.",
        ["item_spray"] = "Spray refill pack", ["item_spray_d"] = "+4 detergent spray charges per level.",
        ["ermelinda"] = "DONA ERMELINDA", ["boss_wait"] = "She arrives in {n} s", ["boss_hud"] = "Strikes {s}/3 · Spots {n}/{t}",
        ["boss_enter"] = "Dona Ermelinda enters with her white glove! Keep the marked spots spotless!",
        ["boss_ok"] = "Spot approved! {n} to go.", ["boss_relief"] = "'Hmph. Much better.' She carries on.", ["boss_strike"] = "She found mess! 'Tsc tsc tsc...' Strike {n}/3. Clean it within {s} s or she strikes again!",
        ["boss_fail"] = "Three strikes! She leaves with a deep sigh. Try again.", ["buba_surprise"] = "Buba left a new surprise!",
        ["intro4"] = "The inspection! She arrives in {n} s. Clean up, then keep her marked spots and path clear of mess. Three strikes and you're out!",
        ["hud_title4"] = "Operation Tidy-Up\nLevel 4 · The Inspection",
        ["ov_text4"] = "Level 4: The Inspection. Dona Ermelinda walks the living room with a white glove while Buba keeps leaving surprises. Three strikes and she leaves.",
        ["cut_skip"] = "Skip", ["cut_calling"] = "Dona Ermelinda calling...", ["cut_intro1"] = "Sunday afternoon. Sr. Custódio had never been so relaxed.", ["cut_intro2"] = "Then the phone rang. It was Dona Ermelinda, his mother-in-law.", ["cut_intro3"] = "\"I'm coming over for a visit. In one hour.\"", ["cut_intro4"] = "Buba, the golden retriever, wagged his tail. He had... digestive plans.", ["cut_pre1_a"] = "The living room. One hour on the clock and a dozen... situations on the floor.", ["cut_pre1_b"] = "Shovel in hand, Sr. Custódio takes a deep breath. Mission Poop-astrophe begins!", ["cut_pre2_a"] = "The neighbours' birthday party is in the garden. So, unfortunately, is the mess.", ["cut_pre2_b"] = "Dried crusts, muddy puddles and a guest list that must never find out.", ["cut_pre3_a"] = "The kitchen: the last room before the grand finale.", ["cut_pre3_b"] = "Spray in hand, Sr. Custódio hears a car outside. Surely it's nothing...", ["cut_pre4_a"] = "The doorbell rings. Dona Ermelinda has arrived, white glove and all.", ["cut_pre4_b"] = "Three strikes and the visit is over. Keep her path spotless!", ["cut_post1_a"] = "Living room spotless! Sr. Custódio is very proud of himself.", ["cut_post1_b"] = "Buba sits very innocently. Nothing to see here.", ["cut_post2_a"] = "The party is saved. The neighbours suspect nothing.", ["cut_post2_b"] = "Buba is wearing a suspicious party hat.", ["cut_post3_a"] = "The kitchen shines. Sr. Custódio finally relaxes.", ["cut_post3_b"] = "Then a shadow at the door: Dona Ermelinda! The real inspection begins.", ["cut_end1"] = "Dona Ermelinda inspected every corner, every shelf, every... everything.", ["cut_end2"] = "The white glove stayed white.", ["cut_end3"] = "\"Not bad, Custódio. Not bad at all.\"", ["cut_end4"] = "Buba, however, had one last surprise.", ["cut_end5"] = "THE END",
        ["win4_h"] = "PERFECT! Dona Ermelinda is speechless!", ["win4_p"] = "The white glove stayed white. She even smiled. Buba gets a treat. The end!",
        ["lvl_name4"] = "The Inspection",
        ["sprayready"] = "Detergent spray ready! Aim at a puddle or dried mess and press {k}.", ["b_spray"] = "SPRAY",
        ["pr_spray_desk"] = "SPACE · spray ({n} left)", ["pr_spray_touch"] = "SPRAY ({n} left)",
        ["spray_empty"] = "The spray is empty! Use the mop and scraper.", ["spray_none"] = "Nothing to spray there. Aim at a puddle or dried mess.",
        ["crust_soft"] = "Softened! Scrape it now.", ["spray_bar"] = "Spray {n}/{t}",
        ["twist"] = "DING DONG! Dona Ermelinda's car just pulled up outside!", ["kitchen_clock"] = "SHE'S EARLY",
        ["hud_title3"] = "Operation Tidy-Up\nLevel 3 · The Kitchen",
        ["ov_text3"] = "Level 3: The Kitchen. The final stretch! The detergent spray is yours now, but Buba is at his wildest.",
        ["intro3"] = "Final stretch! Spray (4) loosens puddles and dried mess from a distance. Limited charges!",
        ["win3_h"] = "Kitchen spotless!", ["win3_p"] = "But that was her car outside... Dona Ermelinda is at the door with a white glove. The real inspection is next!",
        ["lvl_name3"] = "The Kitchen",
        ["lvl_locked"] = "locked", ["lvl_done"] = "Completed", ["lvl_ready"] = "Ready to play", ["menu_play"] = "Play", ["menu_continue"] = "Continue", ["menu_levels"] = "Levels", ["menu_settings"] = "Settings", ["menu_quit"] = "Quit", ["menu_back"] = "Back", ["menu_main"] = "Main menu",
        ["lvl_name1"] = "The Living Room", ["lvl_name2"] = "The Garden Party",
        ["mm_on"] = "Minimap: on", ["mm_off"] = "Minimap: off",
        ["scraperready"] = "Scraper ready! Dried mess needs scraping first.", ["b_scrape"] = "SCRAPE",
        ["pr_scrape_desk"] = "HOLD SPACE · scrape", ["pr_scrape_touch"] = "HOLD · scrape",
        ["pr_crust_desk"] = "Dried mess! Press 3 for the scraper", ["pr_crust_touch"] = "Dried mess! Tap SCRAPER",
        ["crust_done"] = "Scraped loose! Now scoop it up.", ["dirty_warn"] = "The bucket water is filthy. Refill it at the tap!",
        ["bucket2"] = "Clean water {n}%",
        ["hud_title2"] = "Operation Tidy-Up\nLevel 2 · The Garden Party", ["party_banner"] = "HAPPY BIRTHDAY!",
        ["win2_h"] = "Party saved! Neighbours none the wiser!", ["win2_p"] = "Buba is under the table with a suspicious party hat.",
        ["next_level"] = "Next level", ["level_btn"] = "Level {n}",
        ["intro2"] = "Garden party! Scrape dried mess (3), scoop poops and mop puddles. Buba will panic early!",
        ["ov_title"] = "Operation Tidy-Up", ["ov_sub"] = "Mission Poop-astrophe",
        ["ov_text2"] = "Level 2: The Garden Party. The neighbours' birthday is on and Buba is nervous. Clean fast, he panics early!",
        ["ov_text"] = "Level 1: The Living Room. Mr. Custódio must clean up every one of Buba's surprises before the mother-in-law arrives.",
        ["pa_title"] = "Paused", ["pa_sub"] = "Mr. Custódio is catching his breath", ["pa_text"] = "Buba is waiting. Do not trust that face.",
        ["p1"] = "Buba makes three colours of mess. Scoop each one up, carry it to the bin of the same colour and dump it. Some hide under rugs and the coffee table.",
        ["p2"] = "Beware: puddles grow until you mop them, radioactive poop pulses (hazard bin!), and slippery dirt makes you slide and drop what you carry.",
        ["how_title"] = "How to play",
        ["desk"] = "Walk: W / S  ·  Turn: A / D or mouse  ·  Sidestep: Q / E  ·  Scoop / dump / put down: Space  ·  Tools: 1 shovel, 2 mop, 3 scraper, 4 spray (hold Space to scrub or scrape)  ·  F: next tool  ·  M: sound  ·  N: minimap  ·  Esc: pause",
        ["touch"] = "Left thumb: up / down walks, left / right turns  ·  Drag on the right to look up / down  ·  Big button: scoop / dump / put down (hold to scrub or scrape). Tap the tool chips on the left to swap tools.",
        ["start"] = "Start", ["start_touch"] = "Tap to start", ["resume"] = "Resume", ["resume_touch"] = "Tap to resume",
        ["win_h"] = "Level Completed! Mother-in-law approved!", ["win_p"] = "Buba is sitting very innocently. Nothing to see here.", ["restart"] = "Restart",
        ["langBtn"] = "Português (PT)",
        ["type_0"] = "brown", ["type_1"] = "green", ["type_2"] = "pink", ["type_3"] = "radioactive", ["hazard"] = "HAZARD", ["dump_here"] = "DUMP HERE",
        ["portrait_banner"] = "EMPLOYEE OF THE MONTH", ["portrait_name"] = "Mr. Custódio",
        ["key_space"] = "SPACE", ["key_tap_btn"] = "tap the button", ["k_prefix_desk"] = "SPACE · ", ["k_prefix_touch"] = "TAP · ", ["the_button"] = "the button",
        ["intro"] = "Scoop poops ({k}) and sort them into the matching bins!",
        ["puddle_hint"] = "Yuck, a puddle! Switch to the mop ({k}).", ["puddle_k_touch"] = "tap MOP", ["puddle_k_desk"] = "press 2",
        ["got"] = "Got a {c} one! Take it to the {c} bin.", ["takeit"] = "Take it to the {c} bin!", ["wrongbin"] = "Wrong bin! A {c} one goes in the {c} bin.",
        ["dumped"] = "Dumped!", ["squeaky"] = "Squeaky clean!", ["togo"] = "{p} {n} to go.",
        ["handsfull"] = "Hands full! Dump what you are carrying first.",
        ["mopready"] = "Mop ready: hold {k} next to a puddle to scrub.", ["shovelready"] = "Shovel ready.",
        ["rev_table"] = "You spotted one hiding under the table!", ["rev_step"] = "Something was hiding under the rug!", ["rev_lift"] = "Found one hiding under the rug!",
        ["slip_carry"] = "Whoa! You slipped and dropped the {c} one!", ["slip_squish"] = "Squish! Slippery!", ["slip_puddle"] = "Whoa! Slippery puddle!",
        ["bump_carry"] = "Buba crashed into you! You dropped the {c} one!", ["bump"] = "Oof! Buba bumped you!",
        ["zap"] = "Bzzt! Radiation pulse! Time your approach between pulses.",
        ["panic"] = "Buba is panicking! Watch the clean spots...",
        ["final"] = "Buba dropped a special golden {c} one! Grab it FAST or it will explode!",
        ["boom"] = "BOOM! It exploded into a puddle and {n} little ones!",
        ["pr_dump"] = "dump in the {c} bin", ["pr_wrong"] = "Wrong bin · find the {c} one", ["pr_carry"] = "Carrying {c} · find the {c} bin",
        ["pr_scrub_touch"] = "HOLD · scrub", ["pr_scrub_desk"] = "HOLD SPACE · scrub",
        ["pr_mopnote"] = "The mop is for puddles · {k}", ["pr_mopnote_touch"] = "tap SHOVEL", ["pr_mopnote_desk"] = "press 1 for the shovel",
        ["pr_scoop"] = "scoop", ["pr_lift"] = "lift the rug", ["pr_puddle"] = "Puddle! {k}", ["pr_puddle_touch"] = "Tap MOP", ["pr_puddle_desk"] = "Press 2 for the mop",
        ["b_dump"] = "DUMP", ["b_scrub"] = "SCRUB", ["b_scoop"] = "SCOOP", ["b_refill"] = "REFILL",
        ["tap_label"] = "TAP", ["tap_here"] = "REFILL HERE", ["bucket"] = "Bucket {n}%",
        ["bucket_empty"] = "Bucket empty! Refill it at the tap.", ["bucket_full"] = "Bucket full.",
        ["pr_refill_touch"] = "HOLD · refill bucket", ["pr_refill_desk"] = "HOLD SPACE · refill bucket",
    };

    static readonly Dictionary<string, string> Pt = new Dictionary<string, string>
    {
        ["title"] = "Operação Limpeza: Missão Cóc-tástrofe",
        ["hud_title"] = "Operação Limpeza\nNível 1 · A Sala de Estar",
        ["cleaned"] = "Limpos {n} / {t}", ["music_on"] = "Música: ligada", ["music_off"] = "Música: desligada", ["sfx_on"] = "Efeitos sonoros: ligados", ["sfx_off"] = "Efeitos sonoros: desligados", ["snd_on"] = "Som: ligado (M)", ["snd_off"] = "Som: desligado (M)",
        ["banner"] = "O BUBA ENLOUQUECEU!",
        ["tool1"] = "1 · Pá", ["tool2"] = "2 · Esfregona", ["tool3"] = "3 · Raspador", ["tool4"] = "4 · Spray",
        ["b_drop"] = "LARGAR", ["drop_hint"] = " · ESPAÇO larga", ["drop_hint_touch"] = " · toca para largar", ["dropped_choice"] = "Largaste o cocó {c}. Apanha-o mais tarde!",
        ["shop_locked"] = "chega ao nível {n}", ["shop_new"] = "Há novos artigos disponíveis na loja!",
        ["menu_shop"] = "Loja", ["shop_title"] = "Loja · {n} moedas", ["shop_owned"] = "COMPRADO", ["coins_word"] = "moedas",
        ["coins_hud"] = "Moedas: {n}", ["coins_run"] = "+{n} moedas neste nível (total {t})",
        ["item_shovel2"] = "Pá larga", ["item_shovel2_d"] = "Leva 2 cocós da mesma cor de uma vez.",
        ["item_shovel3"] = "Pá gigante", ["item_shovel3_d"] = "Leva 3 de uma vez. Precisa da pá larga. Pesada!",
        ["pr_stack"] = "apanhar mais um {c}", ["stacked"] = "{n}/{m} cocós {c} na pá. Apanha outro ou despeja-os!",
        ["item_bucket"] = "Balde grande", ["item_bucket_d"] = "A água da esfregona dura quase o dobro.",
        ["item_mop2"] = "Esfregona super-absorvente", ["item_mop2_d"] = "As poças encolhem muito mais depressa ao esfregar.",
        ["item_hose"] = "Mini mangueira de pressão", ["item_hose_d"] = "A sujidade seca sai 2,5x mais depressa com a espátula.",
        ["item_treat"] = "Biscoito de suborno", ["item_treat_d"] = "O Buba fica distraído e corre 30% mais devagar quando entra em pânico.",
        ["item_tongs"] = "Pinças de chumbo", ["item_tongs_d"] = "Os pulsos radioativos já não te eletrocutam.", ["tongs_safe"] = "As pinças de chumbo aguentam o pulso.",
        ["item_slippers"] = "Pantufas antiderrapantes", ["item_slippers_d"] = "Acabou-se o escorregar em poças e cocós esmagados.",
        ["item_spray"] = "Recarga de spray", ["item_spray_d"] = "+4 cargas de spray de detergente por nível.",
        ["ermelinda"] = "DONA ERMELINDA", ["boss_wait"] = "Ela chega em {n} s", ["boss_hud"] = "Faltas {s}/3 · Locais {n}/{t}",
        ["boss_enter"] = "A Dona Ermelinda entra com a luva branca! Mantém os locais marcados impecáveis!",
        ["boss_ok"] = "Local aprovado! Faltam {n}.", ["boss_relief"] = "'Hmpf. Muito melhor.' Ela continua.", ["boss_strike"] = "Ela encontrou porcaria! 'Tsc tsc tsc...' Falta {n}/3. Limpa em {s} s ou ela marca outra!",
        ["boss_fail"] = "Três faltas! Ela sai com um grande suspiro. Tenta outra vez.", ["buba_surprise"] = "O Buba deixou uma nova surpresa!",
        ["intro4"] = "A inspecção! Ela chega em {n} s. Limpa tudo e depois mantém os locais marcados e o caminho dela livres. Três faltas e acabou!",
        ["hud_title4"] = "Operação Limpeza\nNível 4 · A Inspecção",
        ["ov_text4"] = "Nível 4: A Inspecção. A Dona Ermelinda percorre a sala com uma luva branca enquanto o Buba continua a deixar surpresas. Três faltas e ela vai-se embora.",
        ["cut_skip"] = "Saltar", ["cut_calling"] = "A Dona Ermelinda a ligar...", ["cut_intro1"] = "Domingo à tarde. O Sr. Custódio nunca esteve tão descansado.", ["cut_intro2"] = "Então o telefone tocou. Era a Dona Ermelinda, a sogra.", ["cut_intro3"] = "\"Vou fazer-vos uma visita. Daqui a uma hora.\"", ["cut_intro4"] = "O Buba, o golden retriever, abanou a cauda. Tinha... planos digestivos.", ["cut_pre1_a"] = "A sala. Uma hora no relógio e uma dúzia de... situações no chão.", ["cut_pre1_b"] = "Pá na mão, o Sr. Custódio respira fundo. Começa a Missão Cóc-tástrofe!", ["cut_pre2_a"] = "A festa de anos dos vizinhos é no jardim. E, infelizmente, a porcaria também.", ["cut_pre2_b"] = "Sujidade seca, poças de lama e uma lista de convidados que nunca pode saber.", ["cut_pre3_a"] = "A cozinha: a última divisão antes do grande final.", ["cut_pre3_b"] = "Com o spray na mão, o Sr. Custódio ouve um carro lá fora. Deve ser nada...", ["cut_pre4_a"] = "Toca a campainha. A Dona Ermelinda chegou, de luva branca e tudo.", ["cut_pre4_b"] = "Três faltas e a visita acaba. Mantém o caminho dela impecável!", ["cut_post1_a"] = "Sala impecável! O Sr. Custódio está muito orgulhoso de si.", ["cut_post1_b"] = "O Buba está sentado, todo inocente. Não há nada para ver aqui.", ["cut_post2_a"] = "A festa está salva. Os vizinhos nem desconfiam.", ["cut_post2_b"] = "O Buba usa um chapéu de festa suspeito.", ["cut_post3_a"] = "A cozinha brilha. O Sr. Custódio finalmente relaxa.", ["cut_post3_b"] = "Então, uma sombra à porta: a Dona Ermelinda! A verdadeira inspeção começa.", ["cut_end1"] = "A Dona Ermelinda inspecionou cada canto, cada prateleira, cada... tudo.", ["cut_end2"] = "A luva branca ficou branca.", ["cut_end3"] = "\"Nada mau, Custódio. Nada mau mesmo.\"", ["cut_end4"] = "O Buba, no entanto, tinha uma última surpresa.", ["cut_end5"] = "FIM",
        ["win4_h"] = "PERFEITO! A Dona Ermelinda ficou sem palavras!", ["win4_p"] = "A luva branca ficou branca. Ela até sorriu. O Buba ganha um petisco. Fim!",
        ["lvl_name4"] = "A Inspecção",
        ["sprayready"] = "Spray de detergente pronto! Aponta a uma poça ou sujidade seca e carrega em {k}.", ["b_spray"] = "SPRAY",
        ["pr_spray_desk"] = "ESPAÇO · pulverizar ({n} restantes)", ["pr_spray_touch"] = "SPRAY ({n} restantes)",
        ["spray_empty"] = "O spray acabou! Usa a esfregona e o raspador.", ["spray_none"] = "Nada para pulverizar ali. Aponta a uma poça ou sujidade seca.",
        ["crust_soft"] = "Amoleceu! Raspa agora.", ["spray_bar"] = "Spray {n}/{t}",
        ["twist"] = "DING DONG! O carro da Dona Ermelinda acabou de chegar!", ["kitchen_clock"] = "ELA CHEGOU CEDO",
        ["hud_title3"] = "Operação Limpeza\nNível 3 · A Cozinha",
        ["ov_text3"] = "Nível 3: A Cozinha. A recta final! Agora tens o spray de detergente, mas o Buba está no seu pior.",
        ["intro3"] = "Recta final! O spray (4) amolece poças e sujidade seca à distância. Cargas limitadas!",
        ["win3_h"] = "Cozinha impecável!", ["win3_p"] = "Mas aquele era o carro dela... A Dona Ermelinda está à porta com a luva branca. A verdadeira inspecção é a seguir!",
        ["lvl_name3"] = "A Cozinha",
        ["lvl_locked"] = "bloqueado", ["lvl_done"] = "Concluído", ["lvl_ready"] = "Pronto a jogar", ["menu_play"] = "Jogar", ["menu_continue"] = "Continuar", ["menu_levels"] = "Níveis", ["menu_settings"] = "Definições", ["menu_quit"] = "Sair", ["menu_back"] = "Voltar", ["menu_main"] = "Menu principal",
        ["lvl_name1"] = "A Sala de Estar", ["lvl_name2"] = "A Festa no Jardim",
        ["mm_on"] = "Minimapa: ligado", ["mm_off"] = "Minimapa: desligado",
        ["scraperready"] = "Raspador pronto! A sujidade seca tem de ser raspada primeiro.", ["b_scrape"] = "RASPAR",
        ["pr_scrape_desk"] = "SEGURA ESPAÇO · raspar", ["pr_scrape_touch"] = "SEGURA · raspar",
        ["pr_crust_desk"] = "Sujidade seca! Carrega no 3 para o raspador", ["pr_crust_touch"] = "Sujidade seca! Toca em RASPADOR",
        ["crust_done"] = "Soltou-se! Agora apanha-o.", ["dirty_warn"] = "A água do balde está imunda. Enche-o na torneira!",
        ["bucket2"] = "Água limpa {n}%",
        ["hud_title2"] = "Operação Limpeza\nNível 2 · A Festa no Jardim", ["party_banner"] = "PARABÉNS!",
        ["win2_h"] = "Festa salva! Os vizinhos nem desconfiam!", ["win2_p"] = "O Buba está debaixo da mesa com um chapéu de festa suspeito.",
        ["next_level"] = "Próximo nível", ["level_btn"] = "Nível {n}",
        ["intro2"] = "Festa no jardim! Raspa a sujidade seca (3), apanha cocós e esfrega poças. O Buba entra em pânico cedo!",
        ["ov_title"] = "Operação Limpeza", ["ov_sub"] = "Missão Cóc-tástrofe",
        ["ov_text2"] = "Nível 2: A Festa no Jardim. É o aniversário dos vizinhos e o Buba está nervoso. Limpa depressa, ele entra em pânico cedo!",
        ["ov_text"] = "Nível 1: A Sala de Estar. O Sr. Custódio tem de limpar todas as surpresas do Buba antes de a sogra chegar.",
        ["pa_title"] = "Em pausa", ["pa_sub"] = "O Sr. Custódio está a recuperar o fôlego", ["pa_text"] = "O Buba está à espera. Não confies naquela cara.",
        ["p1"] = "O Buba faz porcaria em três cores. Apanha cada uma, leva-a ao caixote da mesma cor e despeja-a. Algumas escondem-se debaixo dos tapetes e da mesa de centro.",
        ["p2"] = "Cuidado: as poças alastram até as esfregares, o cocó radioativo emite pulsos (caixote do perigo!) e a sujidade escorregadia faz-te deslizar e largar o que levas.",
        ["how_title"] = "Como jogar",
        ["desk"] = "Andar: W / S  ·  Rodar: A / D ou rato  ·  Deslocar: Q / E  ·  Apanhar / despejar / pousar: Espaço  ·  Ferramentas: 1 pá, 2 esfregona, 3 raspador, 4 spray (segura o Espaço para esfregar ou raspar)  ·  F: próxima ferramenta  ·  M: som  ·  N: minimapa  ·  Esc: pausa",
        ["touch"] = "Polegar esquerdo: cima / baixo anda, esquerda / direita roda  ·  Arrasta à direita para olhar para cima / baixo  ·  Botão grande: apanhar / despejar / pousar (segura para esfregar ou raspar). Toca nas ferramentas à esquerda para as trocar.",
        ["start"] = "Começar", ["start_touch"] = "Toca para começar", ["resume"] = "Continuar", ["resume_touch"] = "Toca para continuar",
        ["win_h"] = "Nível Concluído! Sogra aprovada!", ["win_p"] = "O Buba está sentado, todo inocente. Não há nada para ver aqui.", ["restart"] = "Recomeçar",
        ["langBtn"] = "English",
        ["type_0"] = "castanho", ["type_1"] = "verde", ["type_2"] = "rosa", ["type_3"] = "radioativo", ["hazard"] = "PERIGO", ["dump_here"] = "DESPEJA!",
        ["portrait_banner"] = "FUNCIONÁRIO DO MÊS", ["portrait_name"] = "Sr. Custódio",
        ["key_space"] = "ESPAÇO", ["key_tap_btn"] = "toca no botão", ["k_prefix_desk"] = "ESPAÇO · ", ["k_prefix_touch"] = "TOCA · ", ["the_button"] = "o botão",
        ["intro"] = "Apanha os cocós ({k}) e separa-os pelos caixotes da mesma cor!",
        ["puddle_hint"] = "Eca, uma poça! Muda para a esfregona ({k}).", ["puddle_k_touch"] = "toca em ESFREGONA", ["puddle_k_desk"] = "carrega no 2",
        ["got"] = "Apanhaste um cocó {c}! Leva-o ao caixote {c}.", ["takeit"] = "Leva-o ao caixote {c}!", ["wrongbin"] = "Caixote errado! Um cocó {c} vai para o caixote {c}.",
        ["dumped"] = "Despejado!", ["squeaky"] = "Limpinho!", ["togo"] = "{p} Faltam {n}.",
        ["handsfull"] = "Mãos ocupadas! Despeja primeiro o que levas.",
        ["mopready"] = "Esfregona pronta: segura {k} ao pé de uma poça para esfregar.", ["shovelready"] = "Pá pronta.",
        ["rev_table"] = "Descobriste um escondido debaixo da mesa!", ["rev_step"] = "Havia algo escondido debaixo do tapete!", ["rev_lift"] = "Encontraste um escondido debaixo do tapete!",
        ["slip_carry"] = "Uau! Escorregaste e largaste o cocó {c}!", ["slip_squish"] = "Squish! Escorregadio!", ["slip_puddle"] = "Uau! Poça escorregadia!",
        ["bump_carry"] = "O Buba chocou contigo! Largaste o cocó {c}!", ["bump"] = "Ai! O Buba empurrou-te!",
        ["zap"] = "Bzzt! Pulso de radiação! Aproxima-te entre pulsos.",
        ["panic"] = "O Buba entrou em pânico! Vigia os sítios limpos...",
        ["final"] = "O Buba largou um cocó {c} dourado especial! Apanha-o DEPRESSA ou vai explodir!",
        ["boom"] = "BUM! Explodiu numa poça e em {n} pequeninos!",
        ["pr_dump"] = "despejar no caixote {c}", ["pr_wrong"] = "Caixote errado · procura o {c}", ["pr_carry"] = "A levar cocó {c} · procura o caixote {c}",
        ["pr_scrub_touch"] = "SEGURA · esfregar", ["pr_scrub_desk"] = "SEGURA ESPAÇO · esfregar",
        ["pr_mopnote"] = "A esfregona é para poças · {k}", ["pr_mopnote_touch"] = "toca em PÁ", ["pr_mopnote_desk"] = "carrega no 1 para a pá",
        ["pr_scoop"] = "apanhar", ["pr_lift"] = "levantar o tapete", ["pr_puddle"] = "Poça! {k}", ["pr_puddle_touch"] = "Toca em ESFREGONA", ["pr_puddle_desk"] = "Carrega no 2 para a esfregona",
        ["b_dump"] = "DESPEJAR", ["b_scrub"] = "ESFREGAR", ["b_scoop"] = "APANHAR", ["b_refill"] = "ENCHER",
        ["tap_label"] = "TORNEIRA", ["tap_here"] = "ENCHER AQUI", ["bucket"] = "Balde {n}%",
        ["bucket_empty"] = "Balde vazio! Enche-o na torneira.", ["bucket_full"] = "Balde cheio.",
        ["pr_refill_touch"] = "SEGURA · encher balde", ["pr_refill_desk"] = "SEGURA ESPAÇO · encher balde",
    };

    // Replaces {name} placeholders: Loc.T("got", ("c", "brown"))
    public static string T(string key, params (string, string)[] args)
    {
        var dict = Lang == "pt" ? Pt : En;
        string s;
        if (!dict.TryGetValue(key, out s) && !En.TryGetValue(key, out s)) return key;
        foreach (var a in args) s = s.Replace("{" + a.Item1 + "}", a.Item2);
        return s;
    }

    public static string TypeName(int type) { return T("type_" + type); }

    public static void Init()
    {
        string lang = "";
        var cf = new ConfigFile();
        if (cf.Load("user://settings.cfg") == Error.Ok) lang = cf.GetValue("game", "lang", "").AsString();
        if (lang != "en" && lang != "pt") lang = OS.GetLocale().StartsWith("pt") ? "pt" : "en";
        Lang = lang;
    }

    public static void Set(string lang)
    {
        Lang = lang;
        var cf = new ConfigFile();
        cf.Load("user://settings.cfg");
        cf.SetValue("game", "lang", lang);
        cf.Save("user://settings.cfg");
        if (Changed != null) Changed();
    }

    public static void Toggle() { Set(Lang == "pt" ? "en" : "pt"); }
}
