using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class TileObject : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    private Tile tile;
    private Image image;
    private Player owner;
    private Vector3 defaultScale;

    public void Initialize(Tile tile, Player owner=null)
    {
        this.tile = tile;
        this.owner = owner;
        image = GetComponent<Image>();

        if (tile)
        {
            image.sprite = Resources.Load<Sprite>("Tiles/" + tile);
        }

        defaultScale = transform.localScale;
    }

    public Tile GetTile()
    {
        return tile;
    }

	public void OnPointerClick(PointerEventData eventData)
	{
        if (owner)
        {
            Debug.Log(tile + " clicked");
            owner.SelectTile(tile);
        }
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		transform.localScale *= 1.5f;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		transform.localScale = defaultScale;
	}
}
