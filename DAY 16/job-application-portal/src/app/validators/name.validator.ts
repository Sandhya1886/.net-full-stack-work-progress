import { AbstractControl, ValidationErrors } from '@angular/forms';

export function nameValidator(control: AbstractControl): ValidationErrors | null {
  if (!control.value) return null;

  const valid = /^[a-zA-Z ]+$/.test(control.value);

  return valid ? null : { invalidName: true };
}