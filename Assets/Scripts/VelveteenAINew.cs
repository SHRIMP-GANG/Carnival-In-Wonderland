using UnityEditor.Purchasing;
using UnityEngine;
using UnityEngine.AI;

public class VelveteenAINew : MonoBehaviour
{
    private NavMeshAgent agent;

    public GameObject target;

    public GameObject target_1;
    public GameObject target_2;
    public GameObject target_3;

    public SpriteRenderer actor;

    public Collider body;

    private enum State { SPAWNED, DESPAWNED };
    private State state;

    private float timer = 0f;
    [SerializeField] private Vector3 startPos = new Vector3(7.64f, 0.45f, -16.7f);

    public bool randomSpawn()
    {

        int randomInt = Random.Range(1, 7);

        if (randomInt == 6)
        {

            return true;

        }
        else
        {

            return false;
        }
    }

    public void randomTarget()
    {

        int randomInt = Random.Range(1, 4);

        switch (randomInt)
        {
            case 1:
                target = target_1;
                break;
            case 2:
                target = target_2;
                break;
            case 3:
                target = target_3;
                break;
        }
    }

    void Start()
    {

        agent = GetComponent<NavMeshAgent>();

        actor = GetComponentInChildren<SpriteRenderer>();

        body = GetComponent<Collider>();

        actor.enabled = false;

        body.enabled = false;

        state = State.DESPAWNED;
    }


    void Update()
    {

        float timerLimit = 3f;

        timer += Time.deltaTime;

        Debug.Log("timer: " + timer + " deltaTime: " + Time.deltaTime);

        if (timer >= timerLimit)
        {

            if (randomSpawn())
            {


                if (state == State.DESPAWNED)
                {
                    randomTarget();

                    state = State.SPAWNED;

                    agent.Warp(startPos);

                    body.enabled = true;

                    // Debug.Log(body.enabled);

                    actor.enabled = true;

                    agent.SetDestination(target.transform.position);

                }
                else
                {

                    agent.SetDestination(target.transform.position);

                }
            }
            else
            {

                if (state == State.SPAWNED)
                {

                    agent.SetDestination(target.transform.position);

                    if (!agent.pathPending)
                    {

                        if (agent.remainingDistance <= agent.stoppingDistance)
                        {

                            if (!agent.hasPath || agent.velocity.sqrMagnitude == 0f)
                            {

                                state = State.DESPAWNED;

                                body.enabled = false;

                                actor.enabled = false;

                                timer = 0f;
                            }
                        }
                    }

                }
                else if (state == State.DESPAWNED)
                {
                    timer = 0f;

                    // transform.position = startPos;
                }
            }
        }
    }
}
