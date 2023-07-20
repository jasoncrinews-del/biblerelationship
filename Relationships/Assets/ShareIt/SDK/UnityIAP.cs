using System;
using System.Collections.Generic;
using ShareIt.IShareIt;
using Unity.Services.Core;
using Unity.Services.Core.Environments;
using UnityEngine;
using UnityEngine.Purchasing;

namespace ShareIt
{
    internal class UnityIAP : MonoBehaviour, IStoreListener, IPay
    {
        /// <summary>
        /// The Unity Purchasing system.
        /// </summary>
        private IStoreController m_StoreController;

        /// <summary>
        /// 
        /// </summary>
        private const string Environment = "production";

        /// <summary>
        /// 内购结果
        /// </summary>
        private Dictionary<string, Action<bool>> _complete = new();

        private bool _initialized;

        private string _payReason;

        private int _payAmount;

        private string _productId;

        private async void Start()
        {
            try
            {
                var options = new InitializationOptions().SetEnvironmentName(Environment);
                await UnityServices.InitializeAsync(options);
            }
            catch (Exception exception)
            {
                // An error occurred during initialization.
            }
        }

        // 
        public void Init(IEnumerable<string> key)
        {
            if (_initialized)
            {
                return;
            }

            _initialized = true;

            var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());

            foreach (var s in key)
            {
                // 可重复购买的商品
                builder.AddProduct(s, ProductType.Consumable);
            }

            UnityPurchasing.Initialize(this, builder);
        }
        
        public void Buy(string key, Action<bool> complete)
        {
            if (_complete.TryAdd(key, complete))
            {
                m_StoreController.InitiatePurchase(key);
            }
        }

        public void Buy(string goodsId, string moneyType, int payAmount, string payReason, string key,
            Action<bool> complete)
        {
            Buy(key, complete);

            _payAmount = payAmount;
            _payReason = payReason;
            _productId = goodsId;
            // Instance.TrackingManager.TrackShopBuyStart(goodsId, moneyType, payAmount, payReason);
        }

        public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
        {
            Debug.Log("In-App Purchasing successfully initialized");
            m_StoreController = controller;
        }

        public void OnInitializeFailed(InitializationFailureReason error)
        {
            OnInitializeFailed(error, null);
        }

        public void OnInitializeFailed(InitializationFailureReason error, string message)
        {
            var errorMessage = $"Purchasing failed to initialize. Reason: {error}.";

            if (message != null)
            {
                errorMessage += $" More details: {message}";
            }

            Debug.Log(errorMessage);
        }

        public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
        {
            var product = args.purchasedProduct;
            if (_complete.ContainsKey(product.definition.id))
            {
                _complete[product.definition.id].Invoke(true);
                _complete.Remove(product.definition.id);
            }

            // Instance.TrackingManager.TrackShopBuyComplete(_productId, product.transactionID, "USD", _payAmount, _payReason);
            return PurchaseProcessingResult.Complete;
        }

        public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
        {
            if (_complete.ContainsKey(product.definition.id))
            {
                _complete[product.definition.id].Invoke(false);
                _complete.Remove(product.definition.id);
            }
        }

        internal void EnableIAP()
        {
            // 
        }
    }
}