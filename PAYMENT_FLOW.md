# Payment Capture Flow

## Overview
This document explains how the PayPal payment capture process works in this e-commerce application.

## Payment Flow Steps

### 1. User Proceeds to Checkout
- User adds items to cart
- Clicks "Proceed to Checkout" from cart page
- System creates an order via `/api/orders` endpoint

### 2. Payment Initialization
When the user lands on `/Checkout?orderId={id}`:

**Frontend (`Views/Checkout/Index.cshtml`):**
- Calls `loadOrder()` function
- Displays order details
- Calls `initPayPal(order)`

**Backend (`/api/payment/create/{orderId}`):**
- Validates order belongs to current user
- Checks order is in "Pending" status
- Creates PayPal order via PayPal SDK
- Saves PayPal order ID to database
- Sets order status to "Processing"
- Returns PayPal approval URL

### 3. PayPal Approval
- User is redirected to PayPal approval URL
- User logs in and approves payment on PayPal
- PayPal redirects back to your application with:
  - `approved=true` parameter
  - `PayerID` parameter

### 4. Payment Capture (Automatic)
When user returns from PayPal:

**Frontend:**
- Detects return parameters (`autoCapture=true` and `token`)
- Automatically calls `completeCheckout()` function
- Calls `capturePayment(orderId)` function
- **No user interaction needed - fully automatic!**

**Backend (`/api/payment/capture/{orderId}`):**
- Validates order belongs to current user
- Retrieves PayPal order ID from database
- Calls PayPal API to capture the approved payment
- Updates order status to "PaymentCompleted"
- Sets payment status to "COMPLETED"
- Returns success response

### 5. Success
- Cart is cleared from localStorage
- User sees success message
- User can view order in "My Orders" page

## API Endpoints

### POST `/api/payment/create/{orderId}`
Creates a PayPal payment order and returns approval URL.

**Request:** `POST /api/payment/create/123`

**Response:**
```json
{
  "orderId": 123,
  "paypalOrderId": "PAYPAL123",
  "approveUrl": "https://www.sandbox.paypal.com/..."
}
```

### POST `/api/payment/capture/{orderId}`
Captures the approved payment.

**Request:** `POST /api/payment/capture/123`

**Response:**
```json
{
  "message": "Payment successful"
}
```

## Frontend JavaScript Functions

### `createPayment(orderId)`
Located in `wwwroot/js/app.js`. Sends POST request to create PayPal payment.

### `capturePayment(orderId)`
Located in `wwwroot/js/app.js`. Sends POST request to capture the approved payment.

### `completeCheckout()`
Located in `Views/Checkout/Index.cshtml`. Handles the complete checkout process when user returns from PayPal.

## Error Handling

The system handles the following error cases:

1. **Order not found:** User tries to access order that doesn't exist or doesn't belong to them
2. **Invalid order status:** Trying to create payment for order that's already paid
3. **PayPal capture fails:** Payment approval was not completed on PayPal side
4. **Network errors:** Connection issues with PayPal API

## Testing the Flow

1. Add products to cart
2. Click "Proceed to Checkout"
3. Login if not already logged in
4. System redirects to PayPal
5. Login to PayPal sandbox (use test credentials)
6. Approve payment
7. Redirect back to checkout page
8. Payment is automatically captured
9. See success message
10. View order in "My Orders"

## PayPal Configuration

Make sure you have:
- PayPal Client ID configured in `appsettings.json`
- PayPal Client Secret configured in `appsettings.json`
- PayPal Sandbox account for testing
- Production PayPal account for live payments

## Troubleshooting

### Payment capture fails
- Check PayPal order ID is saved correctly
- Verify PayPal callback URL is configured
- Check PayPal API credentials
- Review server logs for detailed errors

### User not redirected back
- Check PayPal return URL configuration
- Verify approved=true parameter is in return URL
- Check browser console for JavaScript errors
