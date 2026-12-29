using UnityEngine;

public class SpawnController : MonoBehaviour
{
    //Arrays for Prefab spawning
    public GameObject[] packages;
    public GameObject[] stickers;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int packageNumber = Random.Range(0, packages.Length);
        // createPackageWithSticker();
        Instantiate(packages[packageNumber],transform.position, packages[packageNumber].transform.rotation);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    GameObject createPackageWithSticker()
    {
        //add random sticker on random package
        int packageNumber = Random.Range(0, packages.Length);
        int stickerNumber = Random.Range(0, stickers.Length);
        //add sticker/stickers on random stickerlocation
        
        return gameObject;
    }
}
