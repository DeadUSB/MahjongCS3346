using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class TileObject : MonoBehaviour
{
    private Tile tile;
    private Image image;
    private EventTrigger evt;
    private Player owner;

    public void Initialize(Tile tile, Player owner=null)
    {
        this.tile = tile;
        this.owner = owner;
        image = GetComponent<Image>();
        image.sprite = Resources.Load<Sprite>("Tiles/" + tile);

        if (owner)
        {
            evt = GetComponent<EventTrigger>();

            EventTrigger.Entry click = new()
            {
                eventID = EventTriggerType.PointerClick
            };

            click.callback.AddListener((data) => { OnClick((PointerEventData) data); });
            evt.triggers.Add(click);
        }
    }

    public void OnClick(PointerEventData data)
    {
        Debug.Log(tile + " clicked");
        owner.SelectTile(tile);
        // owner.Discard();
    }

    public Tile GetTile()
    {
        return tile;
    }
}
