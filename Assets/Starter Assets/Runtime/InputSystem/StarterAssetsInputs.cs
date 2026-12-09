using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace StarterAssets
{
	public class StarterAssetsInputs : MonoBehaviour
	{
		public Vector2 move;
		public Vector2 look;
		public bool jump;
		public bool shoot;

		public bool cursorLocked = true;
		public bool cursorInputForLook = true;

		public AudioSource audiosource;
		public AudioClip shootSound;
		public void OnMove(InputValue value)
		{
			MoveInput(value.Get<Vector2>());
		}

		public void OnLook(InputValue value)
		{
			if(cursorInputForLook)
			{
				LookInput(value.Get<Vector2>());
			}
		}
		
		public void OnJump(InputValue value)
		{
			JumpInput(value.isPressed);
		}
		
		public void OnShoot(InputValue value)
		{
			ShootInput(value.isPressed);
			audiosource.PlayOneShot(shootSound);
		}

		public void ShootInput(bool newShootState)
		{
			shoot = newShootState;
		}

		public void MoveInput(Vector2 newMoveDirection)
		{
			move = newMoveDirection;
		} 

		public void LookInput(Vector2 newLookDirection)
		{
			look = newLookDirection;
		}
		
		public void JumpInput(bool newJumpState)
		{
			jump = newJumpState;
		}

		private void OnApplicationFocus(bool hasFocus)
		{
			SetCursorState(cursorLocked);
		}

		private void SetCursorState(bool newState)
		{
			Cursor.lockState = newState ? CursorLockMode.Locked : CursorLockMode.None;
		}
	}
	
}