using System;
using System.Collections;
using UnityEngine;

namespace Infrastructure.UI.LoadingCurtain
{
    [RequireComponent(typeof(CanvasGroup))]
    public class LoadingCurtain : MonoBehaviour, ILoadingCurtain
    {
        [SerializeField] private CanvasGroup _curtain;
        
        [Header("Loading Curtain Setup")]
        [SerializeField] private float _initialAlpha = 1;
        [SerializeField] private float _loadingTime = 0.1f;

        private WaitForSeconds _wait;

        private void Start()
        {
            ValidateReference();
        }

        private void ValidateReference()
        {
            if (_curtain == null) 
                _curtain = GetComponent<CanvasGroup>();
            
            _wait = new WaitForSeconds(_loadingTime);
        }

        public void Show()
        {
            gameObject.SetActive(true);
            _curtain.alpha = _initialAlpha;
        }
    
        public void Hide() => StartCoroutine(DoFadeIn());
    
        private IEnumerator DoFadeIn()
        {
            while (_curtain.alpha > 0)
            {
                _curtain.alpha -= _loadingTime;
                yield return _wait;
            }
      
            gameObject.SetActive(false);
        }
    }
}