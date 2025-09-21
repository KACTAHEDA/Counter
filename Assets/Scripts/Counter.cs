using System.Collections;
using TMPro;
using UnityEngine;

public class Counter : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _text;

    private float _delay = 0.5f;
    private int _count = 0;
    private bool _isCounting = false;


    private void Start()
    {
        _text.text = _count.ToString();
    }

    private void Update()
    {
        ToggleCounter();
    }

    private void ToggleCounter()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (_isCounting == false)
            {
                _isCounting = true;
                StartCoroutine(Counting());
            }
            else
            {
                _isCounting = false;
                StopCoroutine(Counting());
            }
        }
    }

    private IEnumerator Counting()
    {
        var wait = new WaitForSeconds(_delay);

        while (_isCounting == true)
        {
            _count++;
            _text.text = _count.ToString();
            yield return wait;
        }
    }
}
