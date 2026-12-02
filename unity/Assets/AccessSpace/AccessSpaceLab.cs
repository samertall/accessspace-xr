using UnityEngine;
using UnityEngine.XR;
using System;
using System.Collections.Generic;

namespace AccessSpace {
// Add to the root of a PICO OS 6 XR sample scene. Keep the SDK XR rig and camera.
public sealed class AccessSpaceLab : MonoBehaviour {
    public Camera viewCamera;
    private int station, completed;
    private bool improved, lastTrigger;
    private readonly bool[] passed = new bool[3];
    private readonly List<GameObject> objects = new List<GameObject>();
    private GameObject target, pointer; private TextMesh status, instruction;
    private float lastAction = -1f;
    private static readonly string[] Names = { "01 / Contrast", "02 / Reach", "03 / Target size" };
    private static readonly string[] Lessons = { "Improve text contrast from 2.0:1 to 14.9:1.", "Bring a distant control into comfortable seated reach.", "Enlarge the selection target to reduce precision demands." };
    private readonly Color navy = new Color32(12,23,39,255), mint = new Color32(110,242,211,255), white = new Color32(235,244,255,255);
    private Vector3 origin; private Quaternion heading;
    void Start() {
        if (!viewCamera) viewCamera = Camera.main;
        if (!viewCamera) { Debug.LogError("AccessSpace: assign the active XR camera."); enabled=false; return; }
        Recenter(); Draw();
    }
    void Recenter() {
        origin = viewCamera.transform.position;
        Vector3 forward = Vector3.ProjectOnPlane(viewCamera.transform.forward,Vector3.up).normalized;
        heading=Quaternion.LookRotation(forward.sqrMagnitude > .01f ? forward : Vector3.forward);
    }
    Vector3 Pos(float x,float y,float z) => origin + heading * new Vector3(x,y,z);
    GameObject Block(string name, Vector3 p,Vector3 scale,Color color,bool clickable=false) {
        var go=GameObject.CreatePrimitive(PrimitiveType.Cube); go.name=name; go.transform.SetParent(transform,true);
        go.transform.position=Pos(p.x,p.y,p.z); go.transform.rotation=heading; go.transform.localScale=scale;
        var shader=Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color") ?? Shader.Find("Standard");
        var mat=new Material(shader); mat.color=color; go.GetComponent<Renderer>().material=mat;
        if(!clickable) go.GetComponent<Collider>().enabled=false;
        objects.Add(go); return go;
    }
    TextMesh Text(string value,float x,float y,float z,float size,Color c) {
        var go=new GameObject("Label"); go.transform.SetParent(transform,true); go.transform.position=Pos(x,y,z);
        go.transform.rotation=heading; var t=go.AddComponent<TextMesh>(); t.text=value; t.anchor=TextAnchor.MiddleCenter;
        t.alignment=TextAlignment.Center; t.fontSize=90; t.characterSize=size/90f; t.color=c;
        objects.Add(go); return t;
    }
    void Button(string action,string label,float x,float y,float z,float w) {
        Block(action,new Vector3(x,y,z),new Vector3(w,.14f,.045f),new Color32(32,68,85,255),true);
        Text(label,x,y,z-.035f,.085f,white);
    }
    void Draw() {
        foreach(var o in objects) if(o) { o.SetActive(false); if(o.TryGetComponent<Renderer>(out var r)) Destroy(r.material); Destroy(o); }
        objects.Clear();
        Block("Backdrop",new Vector3(0,0,2.2f),new Vector3(2.4f,1.52f,.08f),navy);
        Text("ACCESSSPACE / XR LAB",0,.62f,2.14f,.12f,mint);
        Text(Names[station],0,.40f,2.14f,.18f,white);
        Text(improved ? "INCLUSIVE MODE" : "BASELINE MODE",0,.22f,2.14f,.10f,mint);
        instruction=Text(Lessons[station],0,-.33f,2.14f,.075f,white);
        status=Text($"Reviewed {completed}/3  |  Apply a fix, then select the sample",0,-.50f,2.14f,.075f,white);
        Button("Prev","PREVIOUS",-.83f,-.65f,2.09f,.48f);
        Button("Toggle",improved?"RESET SAMPLE":"APPLY FIX",0,-.65f,2.09f,.62f);
        Button("Next","NEXT",.83f,-.65f,2.09f,.48f);
        float x=station==1 ? (improved? .30f:2.05f):0;
        float z=station==1 ? (improved? .85f:3.1f):1.95f;
        float y=station==1 ? (improved? -.12f:.90f):-.035f;
        float w=station==2 ? (improved?.36f:.075f):.43f;
        target=Block("Target",new Vector3(x,y,z),new Vector3(w,station==2?w:.15f,.06f),station==0?(improved?new Color32(16,32,48,255):new Color32(140,149,157,255)):new Color32(30,110,114,255),true);
        Text(station==2?"+":"SELECT",x,y,z-.04f,station==2?(improved?.13f:.04f):.10f,station==0&&!improved?new Color32(205,210,213,255):white);
        if(passed[station]) status.text=$"Reviewed {completed}/3  |  This station is complete";
        pointer=GameObject.CreatePrimitive(PrimitiveType.Sphere); pointer.name="Ray cursor"; pointer.transform.localScale=Vector3.one*.018f; pointer.GetComponent<Collider>().enabled=false; objects.Add(pointer);
    }
    void Activate(string action) {
        if(Time.unscaledTime-lastAction<.15f) return; lastAction=Time.unscaledTime;
        switch(action) {
            case "Prev": station=(station+2)%3; improved=false; Draw(); break;
            case "Next": station=(station+1)%3; improved=false; Draw(); break;
            case "Toggle": improved=!improved; Draw(); break;
            case "Target":
                if(!improved) { status.text="Baseline selected. Apply the inclusive fix to complete."; return; }
                if(!passed[station]) { passed[station]=true; completed++; }
                status.text=completed==3?"LAB COMPLETE / 3 of 3 reviewed":$"Fix confirmed / {completed} of 3 reviewed"; break;
        }
    }
    void Update() {
        var cam=viewCamera.transform;
        Vector3 rayOrigin=cam.position, rayDirection=cam.forward; bool trigger=false;
        var hand=InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        if(hand.isValid && hand.TryGetFeatureValue(CommonUsages.devicePosition,out Vector3 p) && hand.TryGetFeatureValue(CommonUsages.deviceRotation,out Quaternion q)) {
            var space=cam.parent; rayOrigin=space?space.TransformPoint(p):p; rayDirection=(space?space.rotation*q:q)*Vector3.forward;
            hand.TryGetFeatureValue(CommonUsages.triggerButton,out trigger);
        }
        bool select=trigger&&!lastTrigger; lastTrigger=trigger;
#if ENABLE_LEGACY_INPUT_MANAGER
        if(Input.GetKeyDown(KeyCode.R)) { Recenter(); Draw(); return; }
        if(Input.GetKeyDown(KeyCode.Alpha1)) Activate("Prev");
        if(Input.GetKeyDown(KeyCode.Alpha2)) Activate("Toggle");
        if(Input.GetKeyDown(KeyCode.Alpha3)) Activate("Next");
        if(Input.GetKeyDown(KeyCode.Space)) Activate("Target");
        if(Input.GetMouseButtonDown(0)) { var r=viewCamera.ScreenPointToRay(Input.mousePosition); rayOrigin=r.origin; rayDirection=r.direction; select=true; }
#endif
        if(Physics.Raycast(rayOrigin,rayDirection,out RaycastHit hit,8f)) { if(pointer) pointer.transform.position=hit.point-rayDirection*.01f; if(select && hit.collider.transform.IsChildOf(transform)) Activate(hit.collider.gameObject.name); }
        else if(pointer) pointer.transform.position=rayOrigin+rayDirection*2f;
    }
}
}