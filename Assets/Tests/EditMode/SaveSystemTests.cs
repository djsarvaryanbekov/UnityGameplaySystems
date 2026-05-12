using NUnit.Framework;
using Project.Systems.Save;

namespace Project.Tests.EditMode
{
    public class SaveSystemTests
    {
        // In-memory provider for hermetic tests — no file IO.
        private sealed class StubProvider : ISaveProvider
        {
            public string Stored;
            public bool Exists(string slot) => Stored != null;
            public void Write(string slot, string payload) => Stored = payload;
            public string Read(string slot) => Stored;
        }

        private sealed class StubSaveable : ISaveable
        {
            public string SaveKey { get; set; } = "stub";
            public object Captured;
            public string RestoredAs;
            public object CaptureState() => Captured;
            public void RestoreState(object state) => RestoredAs = state as string;
        }

        [System.Serializable] private class SerializableDummy { public int Value; }

        [Test]
        public void Save_WritesPayload()
        {
            var registry = new SaveRegistry();
            var provider = new StubProvider();
            var stub = new StubSaveable { Captured = new SerializableDummy { Value = 5 } };
            registry.Register(stub);

            var service = new SaveService(registry, provider, new JsonSaveSerializer(), bus: null);
            service.Save("slot");

            Assert.IsNotNull(provider.Stored);
            StringAssert.Contains("stub", provider.Stored);
        }

        [Test]
        public void Load_NoFile_ReturnsFalse()
        {
            var service = new SaveService(new SaveRegistry(), new StubProvider(), new JsonSaveSerializer(), bus: null);
            Assert.IsFalse(service.Load("slot"));
        }

        [Test]
        public void SaveThenLoad_DeliversBlobToSaveable()
        {
            var registry = new SaveRegistry();
            var provider = new StubProvider();
            var stub = new StubSaveable { Captured = new SerializableDummy { Value = 7 } };
            registry.Register(stub);

            var service = new SaveService(registry, provider, new JsonSaveSerializer(), bus: null);
            service.Save("slot");
            service.Load("slot");

            Assert.IsNotNull(stub.RestoredAs);
            StringAssert.Contains("7", stub.RestoredAs);
        }
    }
}
