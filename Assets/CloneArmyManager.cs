using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class CloneArmyManager : MonoBehaviour
{
    public GameObject characterPrefab;
    public int cloneCount = 35; // Easily handles 30+ clones
    public float moveSpeed = 3f;
    
    void Start()
    {
        StartCoroutine(CreateClones());
    }
    private System.Collections.IEnumerator CreateClones()
    {
        for (int i = 0; i <cloneCount; i++);
        {
            GameObject clone = Instantiate(characterPrefab);
            Debug.Log("Create Clone");
            SpriteRenderer sRenderer = clone.GetComponent<SpriteRenderer>();

            if (sRenderer != null)
            {
                sRenderer.color = new Color(Random.Range(0f, 1f), Random.Range(0f, 1f), Random.Range(0f, 1f));
            }
            // Start moving this specific clone
            StartCoroutine(MoveClone(clone));
            yield return new WaitForSeconds(1f);
        }
    }

    private System.Collections.IEnumerator MoveClone(GameObject clone)
    {
        // Gives each clone a slightly different random direction
        Vector3 moveDirection = new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), 0f).normalized;
        for (int i = 0; i<10; i++)
        {
            clone.transform.Translate(moveDirection * moveSpeed * Time.deltaTime);
        }
        yield return new WaitForSeconds(0.1f);
    }

}
