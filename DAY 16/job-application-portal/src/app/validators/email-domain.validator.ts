import { AbstractControl, ValidationErrors } from '@angular/forms';

export function emailDomainValidator(control: AbstractControl): ValidationErrors | null {
  if (!control.value) return null;

  const valid = /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(control.value);

  return valid ? null : { invalidEmailDomain: true };
}