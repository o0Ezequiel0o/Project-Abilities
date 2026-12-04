using TMPro;
using UnityEngine;
using VContainer;
using Zeke.Entities;
using Zeke.UI;

public class MoneyScreenLoader : MonoBehaviour
{
    [SerializeField] private UIWindow window;

    private IPlayerProvider playerProvider;

    [Inject]
    public void Construct(IPlayerProvider playerProvider)
    {
        this.playerProvider = playerProvider;
    }

    private void Start()
    {
        playerProvider.OnLocalPlayerSpawned += UpdateInterface;

        if (playerProvider.LocalPlayer != null)
        {
            UpdateInterface(playerProvider.LocalPlayer);
        }
    }

    private void UpdateInterface(LocalPlayer newPlayer)
    {
        MoneyHandler handler = newPlayer.GetComponent<MoneyHandler>();

        handler.onUsedMoney.Subscribe(UpdateMoney);
        handler.onReceivedMoney.Subscribe(UpdateMoney);

        UpdateMoney(handler.Money);
    }

    private void UpdateMoney(MoneyHandler.MoneyUpdateEvent moneyUpdate)
    {
        UpdateMoney(moneyUpdate.money);
    }

    private void UpdateMoney(int money)
    {
        window.TryGetElement<TextMeshProUGUI>("Money").text = $"$ {money}";
    }
}