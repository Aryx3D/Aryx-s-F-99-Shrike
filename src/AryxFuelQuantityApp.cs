using System;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Aryx_LightFighter1
{
    //shrike's fuel economy is so goddamn buns that this is actually useful.
    public class AryxFuelQuantityApp : HUDApp
    {
        [SerializeField]
        private TMP_Text fuelRemainingText;
        [SerializeField]
        private TMP_Text maxFuelText;
        [SerializeField]
        private Gradient fuelGradient;
        [SerializeField]
        private Graphic[] recolourableGraphics; //mitch, graphics exist why did you make 3 separate classes for recolouring shit it's right here!!!


        private Aircraft aircraft;
        private float nextRefresh;
        private float maxFuel = -1f;

        public override void Initialize(Aircraft aircraft)
        {
            this.aircraft = aircraft;
            maxFuel = -1f;
            nextRefresh = 0f;
            Refresh();
        }

        public override void RefreshSettings()
        {
            base.RefreshSettings();
            fuelRemainingText.fontSize = (int)(fontSize * fontSizeMultiplier);
            nextRefresh = 0f;
            Refresh();
        }

        public override void Refresh()
        {
            if (aircraft == null || Time.timeSinceLevelLoad < nextRefresh) return;
            nextRefresh = Time.timeSinceLevelLoad + 0.25f;

            float capacity = 0f;
            foreach (var tank in aircraft.GetFuelTanks())
                if (tank != null) capacity += tank.GetCapacity();

            if (capacity != maxFuel)
            {
                maxFuel = capacity;
                maxFuelText.SetText("{0:0}", maxFuel);
            }

            fuelRemainingText.SetText("{0:0}", aircraft.GetFuelQuantity());
            Color color = fuelGradient.Evaluate(aircraft.GetFuelLevel());
            for (int i = 0; i < recolourableGraphics.Length; i++)
                if (recolourableGraphics[i] != null) recolourableGraphics[i].color = color;
        }
    }
}
