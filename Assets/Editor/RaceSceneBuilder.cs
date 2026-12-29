using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class RaceSceneBuilder
{
    [MenuItem("Tools/ORVYN/Create Racing Demo Scene")]
    public static void CreateScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var groundMat = Mat("Track Asphalt", new Color(.075f,.085f,.095f));
        var grassMat = Mat("Grass", new Color(.12f,.25f,.12f));
        var lineMat = Mat("Track Markings", new Color(.88f,.86f,.72f));
        var carMat = Mat("Car - Racing Red", new Color(.72f,.035f,.025f));
        var glassMat = Mat("Dark Glass", new Color(.035f,.08f,.12f));
        var tireMat = Mat("Rubber", new Color(.018f,.02f,.022f));

        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Landscape"; ground.transform.localScale = new Vector3(18,1,18);
        ground.GetComponent<Renderer>().sharedMaterial = grassMat;

        // A broad closed circuit assembled from straight and curved track sections.
        Vector3[] p = { new(-42,0,-24), new(30,0,-24), new(48,0,-12), new(48,0,20), new(30,0,34), new(-32,0,34), new(-48,0,18), new(-48,0,-10) };
        for (int i=0;i<p.Length;i++)
        {
            Vector3 a=p[i], b=p[(i+1)%p.Length], d=b-a;
            var road=GameObject.CreatePrimitive(PrimitiveType.Cube); road.name="Circuit / asphalt";
            road.transform.position=(a+b)*.5f+Vector3.up*.02f;
            road.transform.rotation=Quaternion.LookRotation(d);
            road.transform.localScale=new Vector3(15,.22f,d.magnitude+2f);
            road.GetComponent<Renderer>().sharedMaterial=groundMat;
        }
        for (int i=0;i<p.Length;i++)
        {
            Vector3 a=p[i], b=p[(i+1)%p.Length], d=(b-a).normalized;
            Vector3 side=Vector3.Cross(Vector3.up,d)*7.7f;
            for(int s=-1;s<=1;s+=2)
            {
                var rail=GameObject.CreatePrimitive(PrimitiveType.Cube); rail.name="Safety barrier";
                rail.transform.position=(a+b)*.5f+side*s+Vector3.up*.75f;
                rail.transform.rotation=Quaternion.LookRotation(b-a);
                rail.transform.localScale=new Vector3(.35f,1.5f,Vector3.Distance(a,b)+1f);
                rail.GetComponent<Renderer>().sharedMaterial=lineMat;
            }
        }
        // Start/finish stripe
        var stripe=GameObject.CreatePrimitive(PrimitiveType.Cube); stripe.name="Start / Finish";
        stripe.transform.position=new Vector3(-5,.16f,-24); stripe.transform.localScale=new Vector3(.8f,.03f,15);
        stripe.GetComponent<Renderer>().sharedMaterial=lineMat;

        var car=new GameObject("ORVYN GT - Player");
        car.transform.position=new Vector3(-28,1.15f,-24);
        car.transform.rotation=Quaternion.Euler(0f,90f,0f);
        var rb=car.AddComponent<Rigidbody>();
        car.AddComponent<BoxCollider>().size=new Vector3(1.9f,.8f,4.2f);
        car.AddComponent<VehicleController>();
        MakeCube("Body",car.transform,new Vector3(0,.35f,0),new Vector3(1.9f,.55f,4.2f),carMat);
        MakeCube("Cabin",car.transform,new Vector3(0,.82f,-.15f),new Vector3(1.45f,.55f,1.9f),glassMat);
        for(int x=-1;x<=1;x+=2) for(int z=-1;z<=1;z+=2)
        {
            var wheel=GameObject.CreatePrimitive(PrimitiveType.Cylinder); wheel.name="Tyre";
            wheel.transform.SetParent(car.transform); wheel.transform.localPosition=new Vector3(x*.98f,.05f,z*1.35f);
            wheel.transform.localRotation=Quaternion.Euler(0,0,90); wheel.transform.localScale=new Vector3(.34f,.18f,.34f);
            wheel.GetComponent<Renderer>().sharedMaterial=tireMat; Object.DestroyImmediate(wheel.GetComponent<Collider>());
        }

        var cameraObject=new GameObject("Chase Camera");
        var cam=cameraObject.AddComponent<Camera>(); cam.fieldOfView=68; cam.farClipPlane=500;
        cameraObject.AddComponent<AudioListener>();
        var chase=cameraObject.AddComponent<ChaseCamera>(); chase.target=car.transform;
        cameraObject.transform.position=car.transform.position+new Vector3(0,4,-8);
        cameraObject.transform.LookAt(car.transform.position);

        var light=new GameObject("Sun").AddComponent<Light>(); light.type=LightType.Directional;
        light.transform.rotation=Quaternion.Euler(48,-32,0); light.intensity=1.2f;
        RenderSettings.ambientLight=new Color(.42f,.45f,.5f);
        new GameObject("Race HUD").AddComponent<RaceHUD>();

        EditorSceneManager.SaveScene(scene,"Assets/Scenes/RacingCircuit.unity");
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/RacingCircuit.unity",true)};
        AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
        Debug.Log("ORVYN Racing demo scene created.");
    }

    static Material Mat(string name, Color color)
    {
        var m=new Material(Shader.Find("Standard")); m.name=name; m.color=color; return m;
    }
    static void MakeCube(string name,Transform parent,Vector3 pos,Vector3 scale,Material mat)
    {
        var g=GameObject.CreatePrimitive(PrimitiveType.Cube); g.name=name; g.transform.SetParent(parent);
        g.transform.localPosition=pos; g.transform.localScale=scale; g.GetComponent<Renderer>().sharedMaterial=mat;
        Object.DestroyImmediate(g.GetComponent<Collider>());
    }
}
