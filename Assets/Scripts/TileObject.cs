using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class TileObject : MonoBehaviour
{
    private Tile tile;
    private Image image;
    private EventTrigger evt;
    private Player owner;

    public void Initialize(Tile tile, Player owner)
    {
        this.tile = tile;
        this.owner = owner;
        image = GetComponent<Image>();
        evt = GetComponent<EventTrigger>();
        image.sprite = Resources.Load<Sprite>("Tiles/" + tile);
        Debug.Log(tile);

        EventTrigger.Entry click = new()
        {
            eventID = EventTriggerType.PointerClick
        };

        click.callback.AddListener((data) => { OnClick((PointerEventData) data); });
        evt.triggers.Add(click);
    }

    public void OnClick(PointerEventData data)
    {
        Debug.Log(tile + " clicked");
        owner.SelectTile(tile);
    }

    public Tile GetTile()
    {
        return tile;
    }
}
