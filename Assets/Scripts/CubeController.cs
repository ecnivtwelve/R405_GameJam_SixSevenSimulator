using UnityEngine;

public class CubeController : MonoBehaviour
{
    public string cubeType;
    public float moveSpeed = 6f;
    public GameObject explosion;
    public GameObject explosionBlack;

    private void Update()
    {
        transform.position += Vector3.back * moveSpeed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        Vector3 hitPosition = transform.position;
        if (other != null)
        {
            hitPosition = other.ClosestPoint(transform.position);
        }

        HandleHit(other.gameObject, hitPosition);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Vector3 hitPosition = transform.position;
        if (collision.contactCount > 0)
        {
            hitPosition = collision.GetContact(0).point;
        }

        HandleHit(collision.gameObject, hitPosition);
    }

    private void HandleHit(GameObject otherObject, Vector3 hitPosition)
    {
        WallController wall = otherObject.GetComponent<WallController>();
        if (wall == null)
        {
            wall = otherObject.GetComponentInParent<WallController>();
        }

        if (wall != null)
        {
            if (cubeType == wall.wallType)
            {
                GameController.Instance.AddScore(cubeType == "Six" ? 6 : 7);
                SpawnExplosion(hitPosition);
            }
            else if (cubeType == "I")
            {
                GameController.Instance.AddScore(120, true);
                SpawnExplosion(hitPosition);
            }
            else
            {
                GameController.Instance.LoseLife(1);
                SpawnBlackExplosion(hitPosition);
            }

            Destroy(gameObject);
            return;
        }

        RoomController room = otherObject.GetComponent<RoomController>();
        if (room == null)
        {
            room = otherObject.GetComponentInParent<RoomController>();
        }

        if (room != null)
        {
            SpawnBlackExplosion(hitPosition);
            GameController.Instance.ShowReaction(GameController.Instance.outImageGuiPrefab);
            Destroy(gameObject);
        }
    }

    private void SpawnExplosion(Vector3 hitPosition)
    {
        Instantiate(explosion, hitPosition, Quaternion.identity);
    }

    private void SpawnBlackExplosion(Vector3 hitPosition)
    {
        if (explosionBlack != null)
        {
            Instantiate(explosionBlack, hitPosition, Quaternion.identity);
        }
    }
}
