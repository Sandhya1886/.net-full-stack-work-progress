import { AbstractControl, ValidationErrors } from '@angular/forms';

export function usernameValidator(control: AbstractControl): ValidationErrors | null {
  if (!control.value) return null;

  const valid = /^[a-zA-Z0-9_]{4,15}$/.test(control.value);

  return valid ? null : { invalidUsername: true };
}