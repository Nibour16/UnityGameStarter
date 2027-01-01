using UnityEngine;
using UnityEngine.SceneManagement;
using UnityGameStarter.Gameplay;
using UnityGameStarter.Gameplay.CharacterMovement;
using UnityGameStarter.Gameplay.GridSystem;
using UnityGameStarter.Gameplay.PlayerSystem;
using UnityGameStarter.SceneManagement;

[RequireComponent(typeof(InputManager))]
public class Player2D_GridBased : BasePlayerMovement, IGridSnappable
{
    [Header("Grid")]
    [SerializeField] private string[] blockableLayers = { "Wall" };
    [SerializeField] private bool releaseCurrentCellOnMovingStart = false;

    private InputManager _inputManager;
    private SnappableGridManager _gridManager;
    private GridBasedMovement _movement;
    public GridBasedMovement Movement => _movement;

    private SnappableGridManager GridManager
    {
        get
        {
            if (!_gridManager)
                _gridManager = FindAnyObjectByType<SnappableGridManager>();

            return _gridManager;
        }
    }

    protected override Transform ControlSource => transform;
    protected override bool UseControlRotation => false;

    protected override Vector2 MoveInput => _inputManager.Move;
    protected override bool PauseInput => _inputManager.Pause;

    public override Vector2 MoveDirection2D => _movement.FaceDirectionVector;

    private void OnEnable()
    {
        if (_movement == null || !_movement.IsValidGrid()) return;

        _movement.SnapOwner();
    }

    private void OnDisable()
    {
        if (_movement == null || !_movement.IsValidGrid()) return;

        _movement.ReleaseCurrentCell();
    }

    protected override void OnInitialized()
    {
        _inputManager = GetComponent<InputManager>();
        SceneFacade.Instance.BindSceneLoaded(InitializeGridMovement);
    }

    private void InitializeGridMovement(Scene scene, LoadSceneMode mode) 
    {
        if (scene != SceneFacade.Instance.ActiveScene) return;

        var gridManager = GridManager;

        if (!gridManager)
        {
            Debug.LogError("GridManager is not setup");
            return;
        }

        if (_movement == null)
        {
            _movement = new GridBasedMovement(gameObject, gridManager, blockableLayers);
        }
        else
            _movement.SetToGrid(gridManager, blockableLayers);
    }

    protected override void OnMoveVelocityHandled(MovementResult result)
    {
        if (_movement == null || !_movement.IsValidGrid()) return;

        _movement.Move(MoveInput, moveSpeed, Time.deltaTime, IsPaused, releaseCurrentCellOnMovingStart);
    }

    public void OnSnapped(string snappedLayer, Vector3Int gridID, Vector3Int coord)
    {
        if (_movement == null || !_movement.IsValidGrid()) return;

        _movement.OnSnapped(snappedLayer, gridID, coord);
    }
}