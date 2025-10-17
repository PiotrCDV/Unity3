using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Windows;

namespace Commands
{
    public partial class CommandsManager : MonoBehaviour
    {
        [SerializeField] private TMP_InputField textField;
        private Dictionary<string, MethodInfo> _commands = new();
        private string _input;

        private void Awake()
        {
            var assemblies = AppDomain.CurrentDomain.GetAssemblies();

            foreach(var assembly in assemblies)
            {
                foreach(MethodInfo methodInfo in assembly.GetTypes().SelectMany(classType=> classType.GetMethods()))
                {
                    var attributes = methodInfo.GetCustomAttributes<CommandAttribute>().ToList();
                    if (attributes.Count == 0) continue;

                    foreach (CommandAttribute attribute in attributes)
                    {
                        Debug.Log($"{attribute.CommandName} | {methodInfo.Name}");
                        _commands.Add(attribute.CommandName, methodInfo);
                       
                    }

                }

            }
            textField.onSubmit.AddListener(OnSubmit);

        }

        private void OnSubmit(string text)
        {
            _input = text;
            ProcessCommand();
            _input = "";
            textField.text= "";
        }

        private void ProcessCommand()
        {
            Debug.Log($"Processing command: {_input}");

            string[] tokens = _input.Split(' ');
            string[] parameterTokens = tokens.Skip(1).ToArray();

            if(tokens.Length == 0)
                return;

            if(!_commands.TryGetValue(tokens[0], out var methodInfo))
            {
                Debug.Log($"Command not found: {tokens[0]}");
                return;
            }

            ParameterInfo[] parameterInfos = methodInfo.GetParameters();


            if(parameterInfos.Length != parameterTokens.Length)
            {
                Debug.Log($"Invalid number of parameters for command: {tokens[0]}");
                return;
            }

            List<object> invocationParams = new List<object>();
            for(int i = 0; i < parameterInfos.Length; i++)
            {
               var parameterInfo = parameterInfos[i]; 
                invocationParams.Add(Convert.ChangeType(parameterTokens[i], parameterInfo.ParameterType));
            }
            
            methodInfo.Invoke(this, invocationParams.ToArray());

        }
    

    }
}

