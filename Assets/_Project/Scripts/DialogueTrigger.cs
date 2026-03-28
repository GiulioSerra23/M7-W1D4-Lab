using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class DialogueTrigger : MonoBehaviour
{
    [Header  ("References")]
    [SerializeField] private TextAsset _inkJason;
    [SerializeField] private GameObject _visualCue;

    [Header ("Events")]
    [SerializeField] private UnityEvent _onDialogueEnd;

    private bool _playerInRange = false;

    private void Start()
    {
        _playerInRange = false;
        _visualCue.SetActive(false);
    }

    private void Update()
    {
        if (_playerInRange && !DialogueManager.Instance.IsDialoguePlaying())
        {
            _visualCue.SetActive(true);

            if (Input.GetButtonDown("Submit"))
            {
                DialogueManager.Instance.EnterDialogueMode(_inkJason, _onDialogueEnd);
            }
        }
        else
        {
            _visualCue.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(!other.CompareTag("Player")) return;

        _playerInRange = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        _playerInRange = false;
    }
}
