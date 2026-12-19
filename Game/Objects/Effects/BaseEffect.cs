using System.Collections.Generic;
using UnityEngine;
using System;
namespace BaldisBasicsPlusExtendedEdition.Game.Objects.Effects
{
    public abstract class BaseEffect : MonoBehaviour, IPrefab
    {
        public static List<Type> allEffects = [];

        private void Awake()
        {
            this.InitializePrefab(1);
        }

        private void Start()
        {
            VirtualStart();
        }

        protected virtual void VirtualStart()
        {

        }

        public virtual void InitializePrefab(int variant)
        {

        }

        public static void RegisterEffect<T>() where T : BaseEffect
        {
            allEffects.Add(typeof(T));
        }

        private void Update()
        {
            VirtualUpdate();
        }

        protected virtual void VirtualUpdate()
        {

        }

        public virtual void Activate()
        {
            if (!gameObject.activeSelf)
            {
                gameObject.SetActive(true);
            }
        }

        protected virtual void PostActivation()
        {

        }
    }
}
