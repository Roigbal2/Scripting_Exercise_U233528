using UnityEngine;

public class Tomato : MonoBehaviour
{
    private bool hitByHay;
    private Collider myCollider;
    private Rigidbody myRigidbody;
    private TomatoSpawner tomatoSpawner;
    public float gotHayDestroyDelay;
    private hayMachine myHayMachine;
    
    void Start()
    {
        myCollider = GetComponent<Collider>();
        myRigidbody = GetComponent<Rigidbody>();

        myHayMachine = FindAnyObjectByType<hayMachine>();
    }

    private void HitByHay()
    {
        tomatoSpawner.RemoveTomatoFromList(gameObject);
        hitByHay = true; 
        
        TweenScale tweenScale = gameObject.AddComponent<TweenScale>();
        tweenScale.targetScale = 0; 
        tweenScale.timeToReachTarget = gotHayDestroyDelay;
        tweenScale.timeToDestroy = gotHayDestroyDelay;

        Destroy(gameObject, gotHayDestroyDelay);

        if (myHayMachine != null)
        {
            myHayMachine.shootInterval = myHayMachine.shootInterval / 1.25f;
        }
    }

    private void OnTriggerEnter (Collider other) 
    {
        if (other.CompareTag("Hay") && !hitByHay)
        {
            Destroy(other.gameObject); 
            HitByHay(); 
        }
    }

    public void SetSpawner(TomatoSpawner spawner)
    {
        tomatoSpawner = spawner;
    }
}