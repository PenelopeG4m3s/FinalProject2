using System.Collections.Generic;
using UnityEngine;

public class GameplayManager : MonoBehaviour
{
    [Header("GameInProgress")]
    public bool GameInProgress;
    [Header("Map Generator")]
    //public GameObject mapGenerator;
    [Header("Prefabs")]
    public GameObject playerControllerPrefab;
    public GameObject playerPawnPrefab;
    public GameObject playerCameraPrefab;
    public GameObject playerCameraTargetPrefab;
    public GameObject playerUIPrefab;
    public GameObject mummyControllerPrefab;
    public GameObject mummyPawnPrefab;
    public GameObject mapPrefab;
    [Header("Lists")]
    public List <GameObject> myChildren;

    public void StartGame()
    {
        if (!GameInProgress)
        {
            SpawnPlayer();
            GameObject tempMap = SpawnMap();
            SpawnEnemy( tempMap.GetComponent<EnemySpawns>().mummySpawns );
            GameInProgress = true;
        }
    }

    public void EndGame()
    {
        // TODO: Destroy all objects
        List<GameObject> objectsToDestroy = new List<GameObject>();
        foreach ( GameObject gameObject in myChildren)
        {
            objectsToDestroy.Add(gameObject);
        }
        foreach ( GameObject gameObject in objectsToDestroy )
        {
            Destroy(gameObject);
            myChildren.Remove(gameObject);
        }
        GameInProgress = false;
    }

    public void SetParent( GameObject childObject )
    {
        childObject.transform.parent = transform;
        myChildren.Add( childObject );
    }

    public void WinGame()
    {
        EndGame();
        GameManager.instance.ActivateWinScreenState();
    }

    public void LoseGame()
    {
        EndGame();
        GameManager.instance.ActivateGameOverScreenState();
    }

    void Update()
    {
        if (GameManager.instance.player_controller.Count == 0 && GameInProgress)
        {
            LoseGame();
        }
    }

    // Spawn stuff
    #region 

    public void SpawnPlayer()
    {
        // Create the pawn
        Pawn_Player tempPlayerPawn = SpawnPlayerPawn( playerPawnPrefab, playerPawnPrefab.transform.position );

        // Spawn the camera target
        Camera_Target tempPlayerCameraTarget = SpawnPlayerCameraTarget( playerCameraTargetPrefab );
        tempPlayerCameraTarget.SetPawn( tempPlayerPawn );

        // Spawn the camera
        Camera_Player tempPlayerCamera = SpawnPlayerCamera( playerCameraPrefab );
        //tempPlayerCamera.pawn = tempPlayerPawn;
        tempPlayerCamera.SetPawn(tempPlayerPawn);
        //tempPlayerCamera.target = tempPlayerPawn.cameraLookAt.transform;
        tempPlayerCamera.target = tempPlayerCameraTarget.transform;
        //tempPlayerCamera.mover = tempPlayerPawn.cameraLookAt.GetComponent<Mover_Camera>();
        tempPlayerCamera.mover = tempPlayerCameraTarget.mover;

        // Create the controller
        Controller_Player tempPlayerController = SpawnPlayerController( playerControllerPrefab );

        tempPlayerController.playerCamera = tempPlayerCamera;

        // Spawn UI
        UI_Player tempPlayerUI = SpawnPlayerUI( playerUIPrefab );
        tempPlayerUI.controller = tempPlayerController;

        // Have the controller possess the pawn
        tempPlayerController.Possess(tempPlayerPawn);
    }

    public void SpawnEnemy( Transform[] enemySpawns )
    {
        for (int i = 0; i < enemySpawns.Length; i++)
        {
            // TODO: Spawn mummy pawn

            Pawn_Mummy tempMummyPawn = SpawnMummyPawn( mummyPawnPrefab );
            tempMummyPawn.transform.position = enemySpawns[i].position;
            tempMummyPawn.transform.rotation = enemySpawns[i].rotation;

            // TODO: Spawn mummy controller

            Controller_Mummy tempMummyController = SpawnMummyController( mummyControllerPrefab );

            tempMummyController.Possess( tempMummyPawn );
        }
    }

    public GameObject SpawnMap()
    {
        GameObject tempMap = Instantiate<GameObject>( mapPrefab, Vector3.zero, Quaternion.identity );
        SetParent( tempMap );
        return tempMap;
    }

    public Pawn_Player SpawnPlayerPawn( GameObject prefab, Vector3 position )
    {
        GameObject tempPawnObject = Instantiate<GameObject>( prefab, position, Quaternion.identity );
        SetParent( tempPawnObject );
        return tempPawnObject.GetComponent<Pawn_Player>();
    }

    public Controller_Player SpawnPlayerController ( GameObject prefab )
    {
        GameObject tempPlayer = Instantiate<GameObject>( prefab, Vector3.zero, Quaternion.identity );
        SetParent( tempPlayer );
        return tempPlayer.GetComponent<Controller_Player>();
    }

    public Pawn_Mummy SpawnMummyPawn( GameObject prefab )
    {
        GameObject tempPawnMummy = Instantiate<GameObject>( prefab, Vector3.zero, Quaternion.identity );
        SetParent( tempPawnMummy );
        return tempPawnMummy.GetComponent<Pawn_Mummy>();
    }

    public Controller_Mummy SpawnMummyController ( GameObject prefab )
    {
        GameObject tempMummy = Instantiate<GameObject>( prefab, Vector3.zero, Quaternion.identity );
        SetParent( tempMummy );
        return tempMummy.GetComponent<Controller_Mummy>();
    }

    public Camera_Player SpawnPlayerCamera ( GameObject prefab )
    {
        GameObject tempPlayerCamera = Instantiate<GameObject>( prefab, Vector3.zero, Quaternion.identity );
        SetParent( tempPlayerCamera );
        return tempPlayerCamera.GetComponent<Camera_Player>();
    }

    public Camera_Target SpawnPlayerCameraTarget( GameObject prefab )
    {
        GameObject tempPlayerCameraTarget = Instantiate<GameObject>( prefab, Vector3.zero, Quaternion.identity );
        SetParent( tempPlayerCameraTarget );
        return tempPlayerCameraTarget.GetComponent<Camera_Target>();
    }

    public UI_Player SpawnPlayerUI( GameObject prefab )
    {
        GameObject tempPlayerUI = Instantiate<GameObject>( prefab, Vector3.zero, Quaternion.identity );
        SetParent( tempPlayerUI );
        return tempPlayerUI.GetComponent<UI_Player>();
    }

    #endregion
}
