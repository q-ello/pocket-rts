using Game.Core.Services;
using UnityEngine;
using Zenject;

namespace Dev
{
    public class TestInjection : MonoBehaviour
    {
        [Inject] private CombatService _combatService;
        private void Start()
        {
            Debug.Log(_combatService != null ? "Injection OK" : "Injection Failed");
        }

        // Update is called once per frame
        void Update()
        {
        
        }
    }
}
