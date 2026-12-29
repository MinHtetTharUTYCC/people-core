import type { ValidationError } from '../types/api';

function normalizeField(field: string) {
	return field.split('.').pop()?.toLowerCase() ?? field.toLowerCase();
}

export function fieldErrors(errors: ValidationError[], field: string): string[] {
	const normalizedField = normalizeField(field);
	return errors
		.filter((error) => normalizeField(error.field) === normalizedField)
		.map((error) => error.message)
		.filter((message, index, messages) => messages.indexOf(message) === index);
}

export function firstFieldError(errors: ValidationError[], field: string): string | null {
	return fieldErrors(errors, field)[0] ?? null;
}
