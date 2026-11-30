using Godot;

// One item of the shop list (Scenes/ShopRow.tscn). The menu fills in the picture, the texts and the price.
public partial class ShopRow : Button
{
    public CenterContainer IconSlot { get { return GetNode<CenterContainer>("%IconSlot"); } }
    public Label NameLabel { get { return GetNode<Label>("%NameLabel"); } }
    public Label DescLabel { get { return GetNode<Label>("%DescLabel"); } }
    public CenterContainer CoinSlot { get { return GetNode<CenterContainer>("%CoinSlot"); } }
    public Label PriceLabel { get { return GetNode<Label>("%PriceLabel"); } }
}
