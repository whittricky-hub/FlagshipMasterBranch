using UnityEngine;

public abstract class Singleton<T> : MonoBehaviour where T : MonoBehaviour  //monoBeavior IS a component
{   //T = the type of singleton, for the class singleton            //T must be a MonoBehaviour
    //generics - allows you to use any type (int vs string)
    private static T instance;      //this is a field (A class level var - if non static it is object level) - global to the class
    public static T Instance {  get { return instance; } }      //This is a property (represents getter and setter methods) - a fancy wrapper for the get and set

    private void Awake() // "Awake" occurs before "Start"
    {
        if(instance == null)
        {
            instance = this as T;       //force casting
        }
        else
        {
            Destroy(gameObject);
        }

    }

}
