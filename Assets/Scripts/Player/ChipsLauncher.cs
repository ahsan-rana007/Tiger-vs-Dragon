using DG.Tweening;
using DG.Tweening.Core.Easing;
using EasyUI.Toast;
using System;
using System.Data;
using System.Threading.Tasks;
using Unity.Netcode;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ChipsLauncher : NetworkBehaviour
{
    [Header("References")]
    [SerializeField] private Transform chipsSpawnPoint;
    [SerializeField] private GameObject chipPrefab;
    [SerializeField] private GameObject currentChip;
    private bool _isInitialized;


    public PositionReferences _positionReferences;
    public CurrencyManagerPlayer CurrencyManager;
    public TDGameStateManager GameState;
    public ChipsMovement ChipsMovementLocal;

    public NetworkVariable<int> numberOfCoinsSpawned = new NetworkVariable<int>();
     
    [HideInInspector]public NetworkVariable<bool> FreshStart = new NetworkVariable<bool>();

    public event Action<int, int> OnBetMade;


    public override void OnNetworkSpawn()
    {
        //_positionReferences = FindObjectOfType<PositionReferences>();
        //chipsSpawnPoint = _positionReferences.SpawnPosition;


        //if (!IsOwner) return;
        //_positionReferences.OnDragonButtonPressed += DragonBet;
        //_positionReferences.OnTigerButtonPressed += TigerBet;
        //_positionReferences.OnEqualButtonPressed += EqualBet;
    }

    private async void init()
    {
        _positionReferences = FindObjectOfType<PositionReferences>();

        chipsSpawnPoint = _positionReferences.SpawnPosition;


        if (!IsOwner) return;
        _positionReferences.OnDragonButtonPressed += DragonBet;
        _positionReferences.OnTigerButtonPressed += TigerBet;
        _positionReferences.OnEqualButtonPressed += EqualBet;
        _positionReferences.OnLeaveButtonPressed += LeaveGame;
    }

    private async void Update()
    {
        if(SceneManager.GetActiveScene().name == "Dragon vs Tiger" && !_isInitialized)
        {
            init();
            this.gameObject.GetComponent<TDGameStateManager>().enabled = true;
            this.gameObject.GetComponent<TDGameStateManager>().init();
            CurrencyManager.init();
            _isInitialized = true;
        }
    }

    private void LeaveGame()
    {
        NetworkManager.Singleton.Shutdown();
    }
    private void EqualBet( int refNum, int typeChip)
    {
        multiplayerSpawnChips(refNum, typeChip);
    }

    private void TigerBet( int refNum, int typeChip)
    {
        multiplayerSpawnChips(refNum, typeChip);
    }

    private void DragonBet( int refNum, int typeChip)
    {
        multiplayerSpawnChips(refNum, typeChip);
    }

    private void multiplayerSpawnChips( int refNum, int typeChip)
    {
        // check if we have enough money to do the current transaction
        if (CurrencyManager.CheckMinReqChipType(typeChip))
        {
            SpawnCoinServerRpc(refNum, typeChip);
            SpawnCoins(refNum, typeChip);

            if (IsOwner)
            {
                CurrencyManager.AmountDeduction(typeChip);
                CurrencyManager.localBetVarValueSet(typeChip, refNum);
                CurrencyManager.ShowLocalVarValue();
            }
        }
        else
        {
            if(IsOwner)
            Toast.Show("Not enough Coins ", 1f);
        }
    }

    private void SpawnCoins(int refNum, int typeChip)
    {
        currentChip = getNonActiveObj(chipsSpawnPoint.gameObject);
        ChipsMovementLocal = currentChip.GetComponent<ChipsMovement>();

        //testing
        ChipsMovementLocal.OnCoinSpawned += UpdatingValue;
        ChipsMovementLocal.BetType = refNum;
        ChipsMovementLocal.ChipType = typeChip;

        currentChip.SetActive(true);
        currentChip.GetComponent<ChipSelection>().chipType = typeChip;
        ChipsMovementLocal._coinDirection = GetRandomWorldPositionInsideButton(derefChipPos(refNum).GetComponent<Button>());
        ChipsMovementLocal.AnimateChip();
        currentChip.GetComponent<PoolableObject>().MarkUsed();

    }

    [ServerRpc]
    private void SpawnCoinServerRpc(int refNum, int typeChip)
    {
        SpawnCoinClientRpc(refNum, typeChip);
    }

    [ClientRpc]
    private void SpawnCoinClientRpc(int refNum, int typeChip)
    {
        if (IsOwner) return;
        SpawnCoins(refNum, typeChip);
    }    

    private void UpdatingValue(int betType, int chipType)
    {
        if (betType == 0)
        {
            _positionReferences.TotalDragonBetLocal += CurrencyManager.MinCoinsToPlayChipType[chipType];
            GameState.ShowUpdatedResultTotalBet(_positionReferences.TotalDragonBets, _positionReferences.TotalDragonBetLocal);
        }
        if (betType == 1)
        {
            _positionReferences.TotalTigerBetLocal += CurrencyManager.MinCoinsToPlayChipType[chipType];
            GameState.ShowUpdatedResultTotalBet(_positionReferences.TotalTigerBets, _positionReferences.TotalTigerBetLocal);
        }
        if (betType == 2)
        {
            _positionReferences.TotalEqualBetLocal += CurrencyManager.MinCoinsToPlayChipType[chipType];
            GameState.ShowUpdatedResultTotalBet(_positionReferences.TotalEqualBets, _positionReferences.TotalEqualBetLocal);
        }
    }

    private GameObject derefChipPos(int refNum)
    {
        if (refNum == 0) return _positionReferences.DragonButtonPos.gameObject;
        if (refNum == 1) return _positionReferences.TigerButtonPos.gameObject;
        if (refNum == 2) return _positionReferences.EqualButtonPos.gameObject;
        return null ;
    }


    // best object pooling strategy

    private GameObject getNonActiveObj(GameObject parentObj)
    {
        GameObject oldest = null;
        float oldestTime = float.MaxValue;

        for (int i = 0; i < parentObj.transform.childCount; i++)
        {
            Transform child = parentObj.transform.GetChild(i);
            PoolableObject poolable = child.GetComponent<PoolableObject>();

            if (!child.gameObject.activeInHierarchy)
            {
                return child.gameObject;
            }

            if (poolable.lastUsedTime < oldestTime)
            {
                oldest = child.gameObject;
                oldestTime = poolable.lastUsedTime;
            }
        }

        // If no inactive, recycle the oldest active one
        if (oldest != null)
        {
            oldest.transform.localScale = Vector3.zero;
            oldest.transform.position = chipsSpawnPoint.position;
            oldest.transform.SetAsLastSibling(); // optional for order
            return oldest;
        }

        return null;
    }


    public Transform GetRandomWorldPositionInsideButton(Button uiButton)
    {
        RectTransform rect = uiButton.GetComponent<RectTransform>();
        Vector3[] worldCorners = new Vector3[4];
        rect.GetWorldCorners(worldCorners);

        Vector3 bottomLeft = worldCorners[0];
        Vector3 topRight = worldCorners[2];

        float width = topRight.x - bottomLeft.x;
        float height = topRight.y - bottomLeft.y;

        float padX = width * _positionReferences.paddingPercent;
        float padY = height * _positionReferences.paddingPercent;

        float minX = bottomLeft.x + padX;
        float maxX = topRight.x - padX;
        float minY = bottomLeft.y + padY;
        float maxY = topRight.y - padY;

        float randomX = UnityEngine.Random.Range(minX, maxX);
        float randomY = UnityEngine.Random.Range(minY, maxY);

        Vector3 randomWorldPos = new Vector3(randomX, randomY, bottomLeft.z); // Keep Z same

        _positionReferences.reusableTransform.position = randomWorldPos;
        return _positionReferences.reusableTransform;
    }

    public override void OnNetworkDespawn()
    {
        if (!IsOwner) return;
        _positionReferences.OnDragonButtonPressed -= DragonBet;
        _positionReferences.OnTigerButtonPressed -= TigerBet;
        _positionReferences.OnEqualButtonPressed -= EqualBet;
    }
}
