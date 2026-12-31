import { AbstractControl, ValidationErrors } from '@angular/forms';

export function ageValidator(control: AbstractControl): ValidationErrors | null {
  const age = Number(control.value);

  if (!control.value) return null;

  return age >= 18 && age <= 60 ? null : { invalidAge: true };
}