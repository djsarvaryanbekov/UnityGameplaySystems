using System.Collections;
using NUnit.Framework;
using Project.Core;
using Project.Core.Events;
using Project.Systems.Inventory;
using UnityEngine.TestTools;

namespace Project.Tests.PlayMode
{
    /// <summary>
    /// One smoke test verifying GameBootstrapper registered the services it should.
    /// Place the demo scene at Assets/_Project/Scenes/GameplaySystemsDemo.unity and add it
    /// to Build Settings for this test to find it.
    /// </summary>
    public class DemoSceneSmokeTests
    {
        [UnityTest]
        public IEnumerator Scene_Loads_AllCoreServicesRegister()
        {
            yield return UnityEngine.SceneManagement.SceneManager.LoadSceneAsync("GameplaySystemsDemo");
            yield return null; // wait one frame for Awake/Start

            Assert.IsTrue(ServiceLocator.TryGet<IEventBus>(out _), "EventBus not registered");
            Assert.IsTrue(ServiceLocator.TryGet<IInventory>(out _), "Inventory not registered");
        }
    }
}
