using System.Collections.Generic;
using UnityEngine;

namespace AzureLight.Presentation
{
    public sealed class ToastView : MonoBehaviour
    {
        private const int Capacity = 2;

        private readonly Queue<Toast> _pool = new(Capacity);

        [SerializeField] private Toast _toastPrefab;

        public void Show(string message, ToastTone tone)
        {
            var toast = _pool.Count < Capacity ? Instantiate(_toastPrefab, transform) : _pool.Dequeue();
            _pool.Enqueue(toast);
            toast.transform.SetAsLastSibling();
            toast.Show(message, tone);
        }
    }
}
