using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettingsPanelManipulatino : MonoBehaviour
{
    [SerializeField] private PositionReferences _gameReferences;
    [SerializeField] private Animator _animator;

    public void DisableSettingsPanel()
    {
        _animator.SetInteger("AnimateManipulate", 2);
    }

    public void EnableSettingsPanel()
    {
        _animator.SetInteger("AnimateManipulate", 1);
    }

    public void GoBackToNuetralState()
    {
        _animator.SetInteger("AnimateManipulate", 3);
    }


}
