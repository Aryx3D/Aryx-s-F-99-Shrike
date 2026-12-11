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
        private float lastRefresh;
        private float refreshDelay = 0.25f;
        private float fuelLevel = 1;
        private float maxFuel = 0f;
        public override void Initialize(Aircraft aircraft)
        {
            this.aircraft = aircraft;
            foreach (var tank in aircraft.GetFuelTanks())
            {
                maxFuel += tank.FuelCapacity;
            }
            maxFuelText.text = maxFuel.ToString();
        }
        public override void RefreshSettings()
        {
            base.RefreshSettings();
            fuelRemainingText.fontSize = (int)((float)fontSize * fontSizeMultiplier);
            Refresh();
        }
        public override void Refresh()
        {
            if (aircraft == null)
                return;

            if (Time.timeSinceLevelLoad > lastRefresh + refreshDelay)
            {
                lastRefresh = Time.timeSinceLevelLoad;
                fuelRemainingText.text = aircraft.GetFuelQuantity().ToString("F0");
                fuelLevel = aircraft.GetFuelLevel();

                for (int i = 0; i < recolourableGraphics.Length; i++)
                {
                    recolourableGraphics[i].color = fuelGradient.Evaluate(fuelLevel);
                }
            }
        }
    }
}
