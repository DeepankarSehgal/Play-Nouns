using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ColliderInformer : MonoBehaviour
{
    public bool WasCombinedIn { get; set; }
    private bool _hasCollided;
    public AudioClip[] hitSfx;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!_hasCollided && !WasCombinedIn)
        {
            _hasCollided = true;
            int rand = Random.Range(0, hitSfx.Length);
            GetComponent<AudioSource>().PlayOneShot(hitSfx[rand]);
            ThrowFruitController.instance.CanThrow = true;
            ThrowFruitController.instance.SpawnAFruit(FruitSelector.instance.NextFruit);
            FruitSelector.instance.PickNextFruit();
            Destroy(this);
        }
    }
}
