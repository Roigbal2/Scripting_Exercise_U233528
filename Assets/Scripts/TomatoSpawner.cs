using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class TomatoSpawner : MonoBehaviour
{
    public bool canSpawn = true;
    public GameObject tomatoPrefab;
    public List<Transform> tomatoSpawnPositions = new List<Transform>();
    public float timeBetweenSpawns;
    private List<GameObject> tomatoList = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void SpawnTomato()
    {
        Vector3 randomPosition = tomatoSpawnPositions[Random.Range(0,tomatoSpawnPositions.Count)].position;
        GameObject tomato = Instantiate(tomatoPrefab, randomPosition, tomatoPrefab.transform.rotation);
        tomatoList.Add(tomato);
        tomato.GetComponent<Tomato>().SetSpawner(this);
    }

    private IEnumerator SpawnRoutine()
    {
        while (canSpawn)
        {
            SpawnTomato();
            yield return new WaitForSeconds(timeBetweenSpawns);
        }
    }

    public void RemoveTomatoFromList(GameObject tomato)
    {
        tomatoList.Remove(tomato);
    }

    public void DestroyAllTomato()
    {
        foreach (GameObject tomato in tomatoList)
        {
            if (tomato != null)
            {
                Destroy(tomato);
            }
        }
        tomatoList.Clear(); 
    }
}
