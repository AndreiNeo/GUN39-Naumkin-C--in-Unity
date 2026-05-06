using System;
using UnityEngine;

namespace DefaultNamespace
{
	[RequireComponent(typeof(PositionSaver))]
	public class ReplayMover : MonoBehaviour
	{
		private PositionSaver _save;

		private int _index;
		private PositionSaver.Data _prev;
		private float _duration;

		private void Start()
		{
			////todo comment: зачем нужны эти проверки?
			/// Проверяют два условия есть ли компанент PositionSaver на обьекте и есть ли записи позицей
			if (!TryGetComponent(out _save) || _save.Records.Count == 0)
			{
				Debug.LogError("Records incorrect value", this);
				//todo comment: Для чего выключается этот компонент?
				// Чтобы остановить выполнение Update()
				enabled = false;
			}
		}

		private void Update()
		{
			var curr = _save.Records[_index];
			//todo comment: Что проверяет это условие (с какой целью)? 
			//Проверяет, наступило ли время записи текущей позиции в игровом времени. 
			// Если текущее игровое время (Time.time) превышает время записи (curr.Time), переходим к следующей записи в списке.
			if (Time.time > curr.Time)
			{
				_prev = curr;
				_index++;
				//todo comment: Для чего нужна эта проверка?
				// Если _index стал равен или больше количества записей, значит, все позиции уже воспроизведены — движение закончено. Компонент отключается
				if (_index >= _save.Records.Count)
				{
					enabled = false;
					Debug.Log($"<b>{name}</b> finished", this);
				}
			}
			//todo comment: Для чего производятся эти вычисления (как в дальнейшем они применяются)?
			//Вычисляется коэффициент интерполяциив для Vector3.Lerp() для плавного перемещения между позициями.
			var delta = (Time.time - _prev.Time) / (curr.Time - _prev.Time);
			//todo comment: Зачем нужна эта проверка?
			// Защита от NaN, если в предыдущем вычислении мы поделили на ноль
			if (float.IsNaN(delta)) delta = 0f;
			//todo comment: Опишите, что происходит в этой строчке так подробно, насколько это возможно
			//Мы перемещаем обект каждый кадр плавными движение без рывков, из точки А _prev.Position в точку B curr.Position за счет delta, которая так же высчитывается каждый кадр от 0 до 1
			transform.position = Vector3.Lerp(_prev.Position, curr.Position, delta);
		}
	}
}