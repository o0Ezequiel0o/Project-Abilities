using System.Collections.Generic;
using UnityEngine;
using System;
using VContainer;
using VContainer.Unity;

public class HeartSpawner : MonoBehaviour
{
    [SerializeField] private Transform parent;
    [SerializeField] private List<HeartOption> options;

    [Serializable]
    public struct HeartOption : IWeighted
    {
        [SerializeField] private GameObject prefab;
        [SerializeField, Min(1)] private int weight;

        public readonly GameObject Prefab => prefab;
        public readonly int Weight => weight;
    }

    private IObjectResolver resolver;

    [Inject]
    public void Construct(IObjectResolver resolver)
    {
        this.resolver = resolver;
    }

    public void Spawn()
    {
        HeartOption selected = WeightedSelect.SelectElement(options);
        resolver.Instantiate(selected.Prefab, parent);
    }
}