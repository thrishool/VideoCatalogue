Video Catalogue
The current solution is a MVC Web Application written in ASP.NET Core 8. It is provides the following functional features:
• Allow users to see a list of video files that have been uploaded to a server media folder
• Allow users to upload new MP4 video files into the server media folder
• Allow users to playback any MP4 video file that is in the server media folder
Here are the technical requirements:
• The web application does not require authentication or authorization.
• The web application is to provide all of its view(s) from one single URL - Home/Index. The default path
should direct to Home/Index, so the path can be omitted and the site can be accessed simply from
'https://localhost:{portNum}/'
• The web application also host an ASP.NET Core Web API. The API exposes 2 types of Services:
List & Display
1.	List a table of showing the filename and file size of each  MP4 video file available in the Media Folder;
2.	Display the video of a chosen entry in the list.
Upload
1.	Upload new videos from an upload form view onto the Media Folder.
• This Media folder for storing the videos is assumed to be in the Root folder of the Application. I have configured the folder Name(Media) to be specified in the configuration settings under the option MediaFolder as per the user's choice.
• The upload API supports uploading one or more MP4 files at a time. If a file with the same name is uploaded more than once, it can be overwritten with the new one.
• Only files with an MP4 extension are allowed to be uploaded into the server’s media folder.
• The upload API should accept uploads of up to 200 megabytes, no more. This limit is enforced for the upload API only. Uploads greater than 200MB should return an appropriate error code. Any other endpoints exposed by the web application should continue to enforce the default ASP.NET upload limit (which is much less than 200MB).
• After the upload form is used to successfully upload content, the user should be shown the updated catalogue view.
• If an error occurs whilst uploading files to the catalogue, the view should stay on the upload form view and inform the user that an error has occurred.
• The request to upload content and access content for playback will work as if it were deployed on a remote web server, with relative references to the media from the origin host of the deployed web application. It is assumed that the permissions to the media folder would just work if deployed on a remote server. The web browser should access video files when playing back no different to how it requests CSS, JavaScript or image files. They should be delivered by the web server as static resource files.
Getting Started
To run this project locally, you will need:
⦁	.NET 8 SDK
