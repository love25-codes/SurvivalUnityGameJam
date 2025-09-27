
//using System.Collections;
//using Unity.VisualScripting;
//using UnityEngine;
//using UnityEngine.UI;

//public class PlayerControls : MonoBehaviour
//{
//    private Rigidbody2D body;
//    [SerializeField]private float speed;
//    private Animator anim;
//    private Collider2D coll;
//    [SerializeField] private LayerMask ground;
//    public int cherries = 0;
//    [SerializeField] private Text cherrytext;
//    public Text WINTEXT;
//    public Text LOSETEXT;
//    private void Awake()
//    {
//        body = GetComponent<Rigidbody2D>();
//        anim = GetComponent<Animator>();
//        coll = GetComponent<Collider2D>();
//    }
//    private void Update()
//    {
//        float horizontalInput = Input.GetAxis("Horizontal");
//        body.velocity = new Vector2(horizontalInput * speed, body.velocity.y);

//        anim.SetBool("player_run", horizontalInput != 0);

//        if(horizontalInput > 0.01f)
//        {
//            transform.localScale = Vector3.one;
//        }
//        else if(horizontalInput < -0.01f)
//       {
//            transform .localScale = new Vector3(-1,1,1);
//        }
//        if (Input.GetButtonDown("Jump") && coll.IsTouchingLayers(ground))
//        {
//            body.velocity = new Vector2(body.velocity.x, speed);
//        }


//    }

//    private void OnTriggerEnter2D(Collider2D collision)
//    {
//        if (collision.tag == "collectable")
//        {
//            Destroy(collision.gameObject);
//            cherries += 1;
//            cherrytext.text = cherries.ToString();
//        }
//        if (collision.tag == "power")
//        {
//            Destroy(collision.gameObject);
//            body.velocity = new Vector2(body.velocity.x * 25,speed);
//            GetComponent<SpriteRenderer>().color = Color.yellow;
//            StartCoroutine(ResetPower());
//        }
//        if(collision.tag == "Win")
//        {
//            Debug.Log("Player touched the WIN box!");
//            WINTEXT.gameObject.SetActive(true);
//#if UNITY_EDITOR
//            UnityEditor.EditorApplication.isPlaying = false;
//#else
//    Application.Quit();  
//#endif
//        }

//    }
//    private void OnCollisionEnter2D(Collision2D other)
//    {
//        if(other.gameObject.tag == "enemy" )
//        {
//            if (GetComponent<Rigidbody2D>().velocity.y < 0)
//            {
//                Destroy(other.gameObject);

//            }
//            else
//            {
//                cherries -= 2;
//                cherrytext.text = cherries.ToString();
//            }
//        }

//    }
//    private IEnumerator ResetPower()
//    {
//        yield return new WaitForSeconds(5);
//        body.velocity = new Vector2(body.velocity.x, speed);
//        GetComponent<SpriteRenderer>().color = Color.white;


//    }


//}
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerControls : MonoBehaviour
{
    private Rigidbody2D body;
    [SerializeField] private float speed;
    private Animator anim;
    private Collider2D coll;
    [SerializeField] private LayerMask ground;
    public int cherries = 0;
    [SerializeField] private Text cherrytext;
    public Text WINTEXT;
    public Text LOSETEXT;   // new field

    private void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        coll = GetComponent<Collider2D>();
    }

    private void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        body.velocity = new Vector2(horizontalInput * speed, body.velocity.y);

        anim.SetBool("player_run", horizontalInput != 0);

        if (horizontalInput > 0.01f)
            transform.localScale = Vector3.one;
        else if (horizontalInput < -0.01f)
            transform.localScale = new Vector3(-1, 1, 1);

        if (Input.GetButtonDown("Jump") && coll.IsTouchingLayers(ground))
            body.velocity = new Vector2(body.velocity.x, speed);

        
        if (cherries <= 0)
        {
            LOSETEXT.gameObject.SetActive(true);

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "collectable")
        {
            Destroy(collision.gameObject);
            cherries += 1;
            cherrytext.text = cherries.ToString();
        }

        if (collision.tag == "power")
        {
            Destroy(collision.gameObject);
            body.velocity = new Vector2(body.velocity.x * 25, speed);
            GetComponent<SpriteRenderer>().color = Color.yellow;
            StartCoroutine(ResetPower());
        }

        if (collision.tag == "Win")
        {
            WINTEXT.gameObject.SetActive(true);

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
        if(collision.tag == "fire")
        {
            LOSETEXT.gameObject.SetActive(true);

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
        if(collision.tag == "offsaw")
        {
            LOSETEXT.gameObject.SetActive(true);

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
        if(collision.tag == "spikeBox")
            {
            LOSETEXT.gameObject.SetActive(true);

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif

        }
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.tag == "enemy")
        {
            if (GetComponent<Rigidbody2D>().velocity.y < 0)
            {
                Destroy(other.gameObject);
            }
            else
            {
                cherries -= 2;
                cherrytext.text = cherries.ToString();
            }
        }
    }

    private IEnumerator ResetPower()
    {
        yield return new WaitForSeconds(5);
        body.velocity = new Vector2(body.velocity.x, speed);
        GetComponent<SpriteRenderer>().color = Color.white;
    }
}

