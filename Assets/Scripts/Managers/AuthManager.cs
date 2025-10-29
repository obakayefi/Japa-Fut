using System;
using System.Threading.Tasks;
using UnityEngine;
using Solana.Unity.Rpc;
using Solana.Unity.SDK;

public class AuthManager : MonoBehaviour
{
    public static AuthManager Instance;
    [SerializeField] private Web3 web3;

    void Awake()
    {
        if (Instance == null) 
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // if (web3 == null)
        //     web3 = GetComponent<Web3>();
        // web3.rpcCluster = RpcCluster.DevNet;
        // Debug.Log($"Web3 initialized on cluster: {web3.rpcCluster}");
    }

    public async void ConnectToWallet()
    {
        try
        {
            await web3.LoginWalletAdapter();
            
            Debug.Log("Wallet connected! address: " + web3);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Failed to connec to wallet " + e.Message);
        }
    }
}