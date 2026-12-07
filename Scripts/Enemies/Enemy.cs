/*
 * Enemy
 * Chases the player using Unity's NavMeshAgent adapted to 2D, and plays a dissolve effect when destroyed.
 * Usage: add it to the enemy prefab together with a NavMeshAgent. Requires a 2D NavMesh baked with NavMeshPlus
 * (https://github.com/h8man/NavMeshPlus). The player needs the "Player" tag.
 * Assign a material whose shader exposes a "_DissolveAmount" property.
 */
using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class Enemy : MonoBehaviour
{
    public float speed = 2f;
    private Transform player;
    private NavMeshAgent agent;

    public Material dissolveMaterial;
    public float dissolveDuration = 1.5f;

    private Material _runtimeMat;
    private bool isDissolving = false;

    void Awake()
    {
        // 2D setup: the agent must not rotate the sprite or use the Y axis as "up"
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        agent.speed = speed;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
            player = playerObj.transform;
    }

    void Update()
    {
        if (player != null && !isDissolving)
        {
            agent.SetDestination(player.position);
        }
    }

    public void DestroyEnemy()
    {
        if (isDissolving) return;
        isDissolving = true;

        if (PlayerScore.Instance != null)
        {
            PlayerScore.Instance.AddScore(100);
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayEnemyDeathSound();
        }

        // Stop moving before dissolving
        if (agent != null)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
            agent.enabled = false;
        }

        StartCoroutine(DissolveAndDestroy());
    }

    private IEnumerator DissolveAndDestroy()
    {
        var renderer = GetComponentInChildren<Renderer>();
        if (renderer != null && dissolveMaterial != null)
        {
            // Instance the material so other enemies are not affected
            _runtimeMat = new Material(dissolveMaterial);
            renderer.material = _runtimeMat;

            float t = 0f;
            while (t < dissolveDuration)
            {
                float dissolveAmount = Mathf.Lerp(0f, 1f, t / dissolveDuration);
                _runtimeMat.SetFloat("_DissolveAmount", dissolveAmount);
                t += Time.deltaTime;
                yield return null;
            }
            _runtimeMat.SetFloat("_DissolveAmount", 1f);
        }

        Destroy(gameObject);
    }
}
