output "api_url" {
  value = aws_apigatewayv2_api.http.api_endpoint
}

output "table_name" {
  value = aws_dynamodb_table.main.name
}

output "lambda_function_name" {
  value = aws_lambda_function.api.function_name
}

output "user_pool_id" {
  value = aws_cognito_user_pool.main.id
}

output "ios_client_id" {
  value = aws_cognito_user_pool_client.ios.id
}

output "dev_client_id" {
  description = "Staging only (ADR-0016); null in prod."
  value       = one(aws_cognito_user_pool_client.dev[*].id)
}
