using System.Collections.Generic;
using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    [SerializeField] private Vector2 minPosition;
    [SerializeField] private Vector2 maxPosition;
    [SerializeField] private GameObject pipe;
    [SerializeField] private int numberOfPipes;

    private List<GameObject> instantiatedPipe = new List<GameObject>();


    void Start()
    {
        ObjectInstantiate();
        InvokeRepeating("Spawn", 0.2f, 1f);
    }

    /// <summary>
    /// This Will create an instance of an object
    /// </summary>
    public void ObjectInstantiate() {
        for (int i = 0; i < numberOfPipes; i++) {
            GameObject obj = Instantiate(pipe);
            obj.SetActive(false);
            obj.transform.SetParent(this.transform,false);
            instantiatedPipe.Add(obj);
        }
    }

    public GameObject GetObjectFromPool() {
        if (instantiatedPipe.Count == 0) {
            Debug.Log("List is empty");
            return null;
        }
        else {
            for (int i = 0; i < instantiatedPipe.Count; i++) {
                GameObject item = instantiatedPipe[i];
                if (!item.activeInHierarchy) {
                    return item;
                }
            }
        }
        return null;
    }

    public void ReturnObjectToPool(GameObject usedObject) {
        usedObject.SetActive(false);
        usedObject.transform.position = Vector3.zero;
        usedObject.transform.rotation = Quaternion.identity;
    }

    public void Spawn() {
        Vector2 position = new Vector2(transform.position.x, Random.Range(minPosition.y, maxPosition.y));
        GameObject pipes = GetObjectFromPool();
        pipes.SetActive(true);
        pipes.transform.position = position;
        pipes.transform.rotation = Quaternion.identity;
    }
}
