using UnityEngine;
using VContainer;
using VContainer.Unity;

public class EasterEggLifetimeScope : LifetimeScope
{
    [SerializeField] private HeartMessageManager heartMessageManager;

    protected override void Configure(IContainerBuilder builder)
    {
        builder.RegisterComponent(heartMessageManager);
    }
}