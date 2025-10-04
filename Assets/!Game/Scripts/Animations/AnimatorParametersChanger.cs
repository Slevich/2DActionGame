using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public class AnimatorParametersChanger : MonoBehaviour
{
    #region Fields
    [Header("References.")]
    [SerializeField]
    private Animator _animator;
    [Header("Parameters.")] 
    [SerializeField]
    private AnimatorParameter[] _parameters = Array.Empty<AnimatorParameter>();

    private ActionUpdate _update;
    private Action _updateAction;
    #endregion
    
    #region Methods

    private void Awake()
    {
        if (_parameters.Length == 0)
            return;
        
        foreach (AnimatorParameter parameter in _parameters)
            parameter.CacheProperty();

        _update = new ActionUpdate();
        _updateAction = delegate
        {
            if (_animator == null) return;

            foreach (AnimatorParameter param in _parameters)
            {
                if (param.SourceComponent == null || param.PropertyInfo == null)
                    continue;
                
                object value = param.PropertyInfo.GetValue(param.SourceComponent);

                switch (param.ParameterType)
                {
                    case AnimatorControllerParameterType.Float:
                        if (value is float f) _animator.SetFloat(param.Name, f);
                        break;
                    case AnimatorControllerParameterType.Int:
                        if (value is int i) _animator.SetInteger(param.Name, i);
                        break;
                    case AnimatorControllerParameterType.Bool:
                        if (value is bool b) _animator.SetBool(param.Name, b);
                        break;
                    case AnimatorControllerParameterType.Trigger:
                        if (value is bool trigger && trigger) _animator.SetTrigger(param.Name);
                        break;
                }
            }
        };
    }

    private void OnEnable() => StartUpdateAnimatorParameters();
    
    private void StartUpdateAnimatorParameters()
    {
        if (_animator == null)
        {
            Debug.LogError("Animator is null!");
            return;
        }
        
        _update.StartUpdate(_updateAction);
    }

    private void OnDisable() => StopUpdateAnimatorParameters();

    private void StopUpdateAnimatorParameters()
    {
        if (_animator == null)
        {
            Debug.LogError("Animator is null!");
            return;
        }
        
        _update.StopUpdate();
    }
    #endregion
}

[Serializable]
public class AnimatorParameter
{
    [field: SerializeField] 
    public string Name { get; set; } = "Param";
    [field: SerializeField]
    public AnimatorControllerParameterType ParameterType { get; set; } = AnimatorControllerParameterType.Float;
    [field: SerializeField]
    public GameObject SourceObject { get; set; } = null;
    [field: SerializeField] 
    public string ComponentName { get; set; } = string.Empty;
    [field: SerializeField] 
    public string PropertyName { get; set; } = string.Empty;

    public Component SourceComponent { get; set; }
    public PropertyInfo PropertyInfo { get; set; }
    
    public void CacheProperty()
    {
        SourceComponent = null;
        PropertyInfo = null;

        if (SourceObject == null || string.IsNullOrEmpty(ComponentName) || string.IsNullOrEmpty(PropertyName))
            return;
        
        Component comp = SourceObject.GetComponents<Component>()
            .FirstOrDefault(c => c.GetType().Name == ComponentName);

        if (comp == null) 
            return;

        SourceComponent = comp;
        PropertyInfo = comp.GetType().GetProperty(PropertyName, BindingFlags.Public | BindingFlags.Instance);
    }
}

#if UNITY_EDITOR
[CustomPropertyDrawer(typeof(AnimatorParameter))]
public class AnimatorParameterDrawer : PropertyDrawer
{
    private static readonly string namePropertyName = "<Name>k__BackingField";
    private static readonly string typePropertyName = "<ParameterType>k__BackingField";
    private static readonly string sourcePropertyName = "<SourceObject>k__BackingField";
    private static readonly string componentNamePropertyName = "<ComponentName>k__BackingField";
    private static readonly string propertyNamePropertyName = "<PropertyName>k__BackingField";
    private static readonly float padding = 2;
    
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);
        float oldLabelWidth = EditorGUIUtility.labelWidth;
        EditorGUIUtility.labelWidth = 150f;
        
        SerializedProperty nameProp = property.FindPropertyRelative(namePropertyName);
        SerializedProperty typeProp = property.FindPropertyRelative(typePropertyName);
        SerializedProperty sourceProp = property.FindPropertyRelative(sourcePropertyName);
        SerializedProperty compNameProp = property.FindPropertyRelative(componentNamePropertyName);
        SerializedProperty propNameProp = property.FindPropertyRelative(propertyNamePropertyName );

        float lineHeight = EditorGUIUtility.singleLineHeight + 10;
        Rect line = new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight);
        
        EditorGUI.PropertyField(line, nameProp);
        line.y += lineHeight;
        
        EditorGUI.PropertyField(line, typeProp);
        line.y += lineHeight;
        
        EditorGUI.PropertyField(line, sourceProp);
        line.y += lineHeight;

        GameObject sourceObj = sourceProp.objectReferenceValue as GameObject;
        if (sourceObj != null)
        {
            Component[] components = sourceObj.GetComponents<Component>()
                                              .Where(comp => comp != null)
                                              .ToArray();

            string[] compNames = components.Select(comp => comp.GetType().Name)
                                           .ToArray();
            int compIndex = Mathf.Max(0, Array.IndexOf(compNames, compNameProp.stringValue));

            compIndex = EditorGUI.Popup(line, "Component", compIndex, compNames);
            if (compIndex >= 0 && compIndex < compNames.Length)
            {
                compNameProp.stringValue = compNames[compIndex];
                line.y += lineHeight;
                Type compType = components[compIndex].GetType();
                string enumName = typeProp.enumNames[typeProp.enumValueIndex];
                AnimatorControllerParameterType selectedType = (AnimatorControllerParameterType)Enum.Parse(typeof(AnimatorControllerParameterType), enumName);
                PropertyInfo[] publicProperties = compType.GetProperties(BindingFlags.Public | BindingFlags.Instance);

                if (publicProperties.Length == 0)
                {
                    EditorGUI.LabelField(line, "No public properties!");
                }
                else
                {
                    PropertyInfo[] props = publicProperties
                        .Where(p => p.CanRead && IsCompatible(p.PropertyType, selectedType))
                        .ToArray();

                    string[] propNames = props.Select(p => p.Name).ToArray();
                    int propIndex = Mathf.Max(0, Array.IndexOf(propNames, propNameProp.stringValue));

                    if (propNames.Length > 0)
                    {
                        propIndex = EditorGUI.Popup(line, "Property", propIndex, propNames);
                        if (propIndex >= 0 && propIndex < propNames.Length)
                            propNameProp.stringValue = propNames[propIndex];
                    }
                    else
                    {
                        EditorGUI.LabelField(line, "No public properties with selected type!");
                    }
                }
            }
        }
        
        EditorGUIUtility.labelWidth = oldLabelWidth;
        EditorGUI.EndProperty();
    }
    
    private bool IsCompatible(Type type, AnimatorControllerParameterType paramType)
    {
        switch (paramType)
        {
            case AnimatorControllerParameterType.Float:
                return type == typeof(float);
            case AnimatorControllerParameterType.Int:
                return type == typeof(int);
            case AnimatorControllerParameterType.Bool:
            case AnimatorControllerParameterType.Trigger:
                return type == typeof(bool);
        }
        return false;
    }

    public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
    {
        return (EditorGUIUtility.singleLineHeight + padding) * 7;
    }
}
#endif