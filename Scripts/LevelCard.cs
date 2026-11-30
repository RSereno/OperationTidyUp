using Godot;

// One card of the level select (Scenes/LevelCard.tscn). The menu fills in the picture, the name and the status.
public partial class LevelCard : Button
{
    public CenterContainer IconSlot { get { return GetNode<CenterContainer>("%IconSlot"); } }
    public Label NameLabel { get { return GetNode<Label>("%NameLabel"); } }
    public Label StatLabel { get { return GetNode<Label>("%StatLabel"); } }
}
