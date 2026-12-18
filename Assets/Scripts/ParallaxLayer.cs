using UnityEngine;


public class ParallaxLayer : MonoBehaviour
{
    public float speed = 1f; 

    private float _startX;    
    private float _width;  

    void Start()
    {
        _startX = transform.position.x;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        _width = sr.sprite.bounds.size.x * transform.localScale.x;
    }

    void Update()
    {
      
        float offset = Mathf.Repeat(Time.time * speed, _width);

        Vector3 pos = transform.position;
        pos.x = _startX + _width / 2f - offset;
        transform.position = pos;
    }
}
