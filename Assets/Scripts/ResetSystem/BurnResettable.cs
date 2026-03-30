using ResetSystem;
using System;
using System.Collections;
using UnityEngine;

public class BurnResettable : MonoBehaviour
{
    [SerializeField] private Renderer _renderer;
    [SerializeField] private float _burnDuration = 1f;

    private MaterialPropertyBlock _mpb;
    private static readonly int BurnAmountID =
        Shader.PropertyToID("_BurnAmount");

    private void Awake()
    {
        _mpb = new MaterialPropertyBlock();
        SetBurn(0f);
    }


    public IEnumerator StartEfect(Action collback)
    {
        yield return Disappear();
        collback?.Invoke();
        yield return Appear();

    }


    public IEnumerator Disappear()
    {
        float t = 0f;

        // 🔥 згораємо
        while (t < 1f)
        {
            t += Time.deltaTime / _burnDuration;
            SetBurn(t);
            yield return null;
        }
        SetBurn(1f);
    }

    public IEnumerator Appear()
    {
        float t = 1f;
        // 🔥 з'являємось назад
        while (t > 0f)
        {
            t -= Time.deltaTime / _burnDuration;
            SetBurn(t);
            yield return null;
        }

        SetBurn(0f);
    }

    private void SetBurn(float value)
    {
        _renderer.GetPropertyBlock(_mpb);
        _mpb.SetFloat(BurnAmountID, value);
        _renderer.SetPropertyBlock(_mpb);
    }
}