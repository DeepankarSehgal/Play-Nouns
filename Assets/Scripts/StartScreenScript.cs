using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Thirdweb;
using System.Threading.Tasks;
using TMPro;
using UnityEngine.UI;

namespace Thirdweb.Examples
{
    public class StartScreenScript : MonoBehaviour
    {
        ThirdwebSDK sdk;

        private Contract contract;
        private string wallet;
        public int balancePublic;

        public GameObject nftHolder;
        public GameObject nftHolderSuccess;

        public Prefab_NFT preFabNFT;

        public AudioClip mintSuccess;
        public Button closeButton;

        [SerializeField]
        private UIManager manager;

        private void Start()
        {
           // sdk = ThirdwebManager.Instance.SDK;
           // wallet = PlayerPrefs.GetString("Address");
           // checkBalance();
        }

      

        //public async void GetNftMedia()
        //{
        //    manager.PopUpNft();
        //    contract = sdk.GetContract("0x9DF3c2C75a92069B99c73bd386961631F143727C");
        //    NFT nft = await contract.ERC1155.Get("0");
        //    Prefab_NFT preFabNFTScript = preFabNFT.GetComponent<Prefab_NFT>();
        //    preFabNFTScript.LoadNFT(nft);
        //}

        //public async void ClaimNFT()
        //{
        //    manager.PopUpNftSuccess();
        //    contract = sdk.GetContract("0x9DF3c2C75a92069B99c73bd386961631F143727C");
        //    nftHolder.SetActive(false);
        //    nftHolderSuccess.transform.GetChild(0).GetChild(4).GetComponent<TextMeshProUGUI>().text = "Waiting For Confirmation";
        //    var data = await contract.ERC1155.Claim("0",1);
        //    GetComponent<AudioSource>().PlayOneShot(mintSuccess);
        //    nftHolderSuccess.transform.GetChild(0).GetChild(4).GetComponent<TextMeshProUGUI>().text = "Success";
        //    print("Success");
        //    closeButton.interactable = true;
        //    //if (data.receipt.confirmations.IsOne)
        //    //{
        //    //    nftHolderSuccess.transform.GetChild(0).GetChild(4).GetComponent<TextMeshProUGUI>().text = "Failed";
        //    //    print("Fail");
        //    //}
        //    //else
        //    //{
        //    //    GetComponent<AudioSource>().PlayOneShot(mintSuccess);
        //    //    nftHolderSuccess.transform.GetChild(0).GetChild(4).GetComponent<TextMeshProUGUI>().text = "Success";
        //    //    print("Success");
        //    //}
        //}

        //public async void checkBalance()
        //{
        //    string address = await sdk.wallet.GetAddress();
        //    Contract contract = sdk.GetContract("0x9DF3c2C75a92069B99c73bd386961631F143727C");
        //    var balance = await contract.ERC1155.BalanceOf(address, "0");
        //    balancePublic = int.Parse(balance);
        //    print(balance + " ****");
        //}
    }
}
