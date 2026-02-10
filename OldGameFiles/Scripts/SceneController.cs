using NUnit.Framework.Internal;
using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;
using UnityEngine.Animations;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Linq;



public class SceneController : MonoBehaviour
{
    private GameObject player;
    private PlayerInteract playerInteractSript;
    private ParentConstraint parentConstraint;
    private PositionConstraint positionConstraint;
    private PositionConstraint mistPositionConstraint;

    void Start()
    {
        player = GameObject.Find("Player");
        playerInteractSript = player.GetComponent<PlayerInteract>();

        if (SceneManager.GetActiveScene().name == "MistyForest" || SceneManager.GetActiveScene().name == "Forest" || SceneManager.GetActiveScene().name == "End")
        {
            parentConstraint = Camera.main.GetComponent<ParentConstraint>();
            positionConstraint = Camera.main.GetComponent<PositionConstraint>();
            mistPositionConstraint = GameObject.Find("MistUpClose")?.GetComponent<PositionConstraint>();
            parentConstraint.SetSource(0, new ConstraintSource { sourceTransform = player.transform, weight = 0.5f });
            positionConstraint.SetSource(0, new ConstraintSource { sourceTransform = player.transform, weight = 1f });
            mistPositionConstraint?.SetSource(0, new ConstraintSource { sourceTransform = player.transform, weight = 1f });
            StartCoroutine(EnterSceneSound());
        }

        if (SceneManager.GetActiveScene().name == "Cave")
        {
            transform.Find("LadderAudioSource").GetComponent<AudioSource>().Play();
            parentConstraint = Camera.main.GetComponent<ParentConstraint>();
            positionConstraint = Camera.main.GetComponent<PositionConstraint>();
            mistPositionConstraint = GameObject.Find("MistUpClose")?.GetComponent<PositionConstraint>();
            parentConstraint.SetSource(0, new ConstraintSource { sourceTransform = player.transform, weight = 1f });
            positionConstraint.SetSource(0, new ConstraintSource { sourceTransform = player.transform, weight = 1f });
        }
    }

    IEnumerator EnterSceneSound() // one frame later
    {
        yield return null;
        if (playerInteractSript.atShopDoor) { transform.Find("DoorAudioSource").GetComponent<AudioSource>().Play(); }
        if (playerInteractSript.atLadder) { transform.Find("LadderAudioSource").GetComponent<AudioSource>().Play(); }
    }

    private void Update()
    {
        if (SceneManager.GetActiveScene().name == "Forest")
        {
            if (GameObject.Find("ExecutionerBoss") == null || GameObject.Find("ExecutionerBoss").GetComponent<Health>().health <= 0)
            {
                FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None).FirstOrDefault(t => t.name == "EndGameText")?.gameObject.SetActive(true);
            }
        }
    }
}
