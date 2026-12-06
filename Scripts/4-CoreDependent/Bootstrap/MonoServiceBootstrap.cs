using UnityEngine;

public class MonoServiceBootstrap
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
    static void LoadAllServices()
    {
        BootstrapData bootstrapData = Resources.Load<BootstrapData>("BootstrapData");
        
        foreach (GameObject service in bootstrapData.MonoBehaviourServicesPrefabs)
        {
            if (service == null) continue;

            GameObject instance = Object.Instantiate(service);
            MonoService monoService = instance.GetComponent<MonoService>();
            instance.name = $"<{monoService.GetType().Name}>";
            Object.DontDestroyOnLoad(instance);
        }
    }
}
