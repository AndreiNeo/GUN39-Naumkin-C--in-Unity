using UnityEngine;

namespace DefaultNamespace
{
	
	[RequireComponent(typeof(PositionSaver))]
	public class EditorMover : MonoBehaviour
	{
		private PositionSaver _save;
		private float _currentDelay;
		
		//todo comment: Что произойдёт, если _delay > _duration?
		// Не успеют зафиксироваться позиции, т.к. после окончания _duration компонент отключится
		[SerializeField,Range ( 0.2f, 1f)]
		private float _delay = 0.5f;
		[SerializeField,Min (0.2f)]
		private float _duration = 5f;

		private void Start()
		{
			//todo comment: Почему этот поиск производится здесь, а не в начале метода Update?
			// для производительности, выполнить разово
			_save = GetComponent<PositionSaver>();
			_save.Records.Clear();
			if (_duration <= _delay) 
			{
				_duration = _delay * 5f;
			}
   
		}

		private void Update()
		{
			_duration -= Time.deltaTime;
			if (_duration <= 0f)
			{
				enabled = false;
				Debug.Log($"<b>{name}</b> finished", this);
				return;
			}
			
			//todo comment: Почему не написать (_delay -= Time.deltaTime;) по аналогии с полем _duration?
			// по сути _delay это "константа" если ипользовать ее то она уйдет в ноль после разого использования
			_currentDelay -= Time.deltaTime;
			if (_currentDelay <= 0f)
			{
				_currentDelay = _delay;
				_save.Records.Add(new PositionSaver.Data
				{
					Position = transform.position,
					//todo comment: Для чего сохраняется значение игрового времени?
					//Фиксируется время для каждой позиции что бы в дальнейшем использовать в ReplayMover для для отоброжения движения обьекта
					Time = Time.time,
				});
			}
		}
	}
}