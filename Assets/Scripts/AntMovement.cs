using UnityEngine;

public class AntMovement : MonoBehaviour
{


    [SerializeField]
    private Transform[] _wayPointArray;
    [SerializeField]
    private Vector2[] _positionsArray;
    private Vector3 _posToGo;
    private int _index;
    private SpriteRenderer _spriteRenderer;
    private Animator _anim;
    [SerializeField]
    private GameObject _player;

    private float _speed;

    [SerializeField]
    private int _speedWalking;
    [SerializeField]
    private float _speedAttack;
    [SerializeField]
    private float _speedAnimation;
    [SerializeField]
    private float _distanceToPlayer;
    private void Awake()
    {


        _speed = _speedWalking;
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _anim = GetComponent<Animator>();

        _positionsArray = new Vector2[_wayPointArray.Length];

        for (int i = 0; i < _wayPointArray.Length; i++)
        {


            _positionsArray[i] = _wayPointArray[i].position;


        }


        _posToGo = _positionsArray[0];
    }


    // Update is called once per frame
    void Update()
    {
        Debug.DrawLine(transform.position, _player.transform.position, Color.red);
        if (Vector2.Distance(transform.position, _player.transform.position) <= _distanceToPlayer)
        {

            AttackPlayer();

        }
        else 
        {


            ChangeTargetPos();


        }

        

        transform.position = Vector3.MoveTowards(transform.position, _posToGo, _speed * Time.deltaTime);
        Flip();

    }


    private void ChangeTargetPos()
    {
        _speed = _speedWalking;
        _anim.speed = 1.0f;

        if (transform.position == _posToGo)
        {

            if (_index == _positionsArray.Length - 1)
            {

                _index = 0;


            }
            else
            {


                _index++;


            }


            _posToGo = _positionsArray[_index];


        }
    }



    private void Flip() 
    {


        if (_posToGo.x > transform.position.x)
        {


            _spriteRenderer.flipX = true;


        }
        else if (_posToGo.x < transform.position.x) 
        {
        
        
            _spriteRenderer.flipX= false;
        
        
        }
    
    
    }
    public void AttackPlayer()
    {



        _speed = _speedAttack;
        _anim.speed = _speedAnimation;
        _posToGo = new Vector2(_player.transform.position.x, _posToGo.y);


    }





    private void OnCollisionEnter2D(Collision2D infoCollision)
    {


        if (infoCollision.collider.CompareTag("Player") 
            && infoCollision.collider.GetComponent<VitaminiMovement>().IsGrounded)
        {


            infoCollision.collider.GetComponent<VitaminiHealth>().TakeDamage(20.0f);


        }
    }
}
