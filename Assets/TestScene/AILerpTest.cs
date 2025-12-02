using Pathfinding;
using UnityEngine;

public class AILerpTest : MonoBehaviour
{
	[SerializeField] private Transform targetPivot;

	private IAstarAI ai;

	private void Awake()
	{
		ai = GetComponent<IAstarAI>();
	}

	private void Start()
	{
		StartMovement(targetPivot.transform.position);
	}

	private void StartMovement(Vector3 targetPosition)
	{
		ai.SetPath(ABPath.Construct(transform.position, targetPosition, null));
	}
}
