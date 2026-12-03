using TMPro;
using UnityEngine;
using VContainer;
using Zeke.Entities;
using Zeke.UI;

public class MoneyScreenLoader : MonoBehaviour
{
    [SerializeField] private UIWindow window;

    private MoneyHandler moneyHandler;

    private Run run;

    [Inject]
    public void Construct(Run run)
    {
        this.run = run;
        run.OnPlayerAdded += OnPlayerAdded;
    }

    private void OnPlayerAdded(Player newPlayer)
    {
        run.OnPlayerAdded -= OnPlayerAdded;

        bool playerHasRequiredComponents = newPlayer.TryGetComponent(out moneyHandler);

        if (!playerHasRequiredComponents) return;

        moneyHandler.onUsedMoney.Subscribe(UpdateMoney);
        moneyHandler.onReceivedMoney.Subscribe(UpdateMoney);

        UpdateMoney(moneyHandler.Money);
    }

    private void UpdateMoney(int money)
    {
        window.TryGetElement<TextMeshProUGUI>("Money").text = $"$ {moneyHandler.Money}";
    }
}