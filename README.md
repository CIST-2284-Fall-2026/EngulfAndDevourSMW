# Engulf&DevourSMW
This update introduces Authentication and Authorization, plus a Contact Form and Blog Page. You can now login with a default admin login. This is stored in secrets.JSON, but as this is just an academic exercise, I will provide the credentials here: Email: admin@engulfanddevour.net Password: Password12345!. You can also click the Register link in the nav menu and register your own email and password. This program does have an admin role assigned to the admin account, but that is not necessary to visit any authentication portions of the site. All you need is to be signed in.  
  
Public Pages:  
Landing Page  
Blog Page  
Register/Login Links (Once authenticated, you instead see Logout, an Account page, and a hidden Contact Submissions link)  
Contact Us  
  
Protected Pages:  
Future Value Calculator  
Balance Sheet  
Reserve Study  
Contact Submissions  
  
The contact form follows the same pattern as other pages utilizing database persistence. I did something similar for the Blog Page, but users can only view content, so it is read only. It utilizes a Data Access Layer (with an associated interface) to access the database. This is injected into the page and used to fetch database content or add/remove submissions from the database. The database table is based on a data model, just like Balance Sheet Line Items, Reserve Study Components, and now the Blog posts and Contact Submissions.  
  
AI Usage: ChatGPT was used on and off to help with ideation and troubleshooting. It is responsible for the appearance of the BlogPostPage - It provided that code unprompted, and I thought it looked good enough to keep. All other code is written by me, with some suggestions by AI. I make notes of those suggestions in the comments.  