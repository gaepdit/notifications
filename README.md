# Notifications API

This application provides an ultra-simple API for publishing notifications to be displayed on various web applications.

[![Georgia EPD-IT](https://raw.githubusercontent.com/gaepdit/gaepd-brand/main/blinkies/blinkies.cafe-gaepdit.gif)](https://github.com/gaepdit)
[![.NET Test](https://github.com/gaepdit/notifications/actions/workflows/dotnet-test.yml/badge.svg)](https://github.com/gaepdit/notifications/actions/workflows/dotnet-test.yml)
[![Quality Gate Status](https://sonarcloud.io/api/project_badges/measure?project=gaepdit_notifications&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=gaepdit_notifications)
[![Lines of Code](https://sonarcloud.io/api/project_badges/measure?project=gaepdit_notifications&metric=ncloc)](https://sonarcloud.io/summary/new_code?id=gaepdit_notifications)

## Notification Entity

A notification has the following properties:

```
(Guid) Id
(string) Message
(DateTime) DisplayStart
(DateTime) DisplayEnd
(bool) Active
```

The `DisplayStart` and `DisplayEnd` properties control when the notification should be displayed. If the `Active`
property is set to `false`, the notification will not be returned by the API.

## Displaying Notifications In Your App

Current notifications are available from the API in two formats, in JSON format at the `/current` endpoint or as HTML at
the `/current-as-html` endpoint.

A simple way to insert the current notifications into your page is to add an empty `<div id="notifications"></div>`
element in your page and then add the following JS inside the closing `</body>` tag. (Change the URL for Dev and UAT
sites as needed for testing purposes.)

```js
<script asp-add-nonce>
    fetch('https://aux.gaepd.org/notifications/current-as-html')
        .then(response => response.text())
        .then(html => {
            const insert = document.querySelector("#notifications");
            insert.insertAdjacentHTML('afterbegin', html);
        })
        .catch(error => console.error('Error: ', error));
</script>
```

This endpoint returns one of the following formats, depending on how many notifications are current. (No data is
returned if there are no current notifications.)

```html
<div class="gaepdit-notifications">
    <div>
        <h3>Notice</h3>
        <div>Single notification</div>
    </div>
</div>
```

```html
<div class="gaepdit-notifications">
    <div>
        <h3>Notices</h3>
        <ul>
            <li>First notification</li>
            <li>Second notification</li>
        </ul>
    </div>
</div>
```

You can use the `notifications` ID or `gaepdit-notifications` class to apply styling. The following CSS works with
Bootstrap and is compatible with dark mode.

```css
/* Notifications 
-------------------------------------------------- */
.gaepdit-notifications {
    padding: 1.25rem;
    margin-top: 1.25rem;
    margin-bottom: 1.25rem;
    color: var(--bs-warning-text-emphasis, inherit);
    background-color: var(--bs-warning-bg-subtle, var(--bs-gray-200));
    border-left: 0.25rem solid var(--bs-warning-border-subtle, var(--bs-gray-400));
}

.gaepdit-notifications ul {
    margin: 0;
}

.gaepdit-notifications li {
    margin: .5rem 0 0;
}
```

## Admin App

The Admin page (`/Admin`) allows you to add notifications and view or remove current and upcoming (scheduled)
notifications. Authentication is required to access the Admin page.

## API Endpoints

### GET `/health`

Returns "OK" if the API is running.

### GET `/version`

Returns the application version number.

### GET `/current`

Returns all currently active notifications (based on the current date and time) in JSON format.

### GET `/current-as-html`

Returns all currently active notifications as an HTML block.

### GET `/future`

Returns all notifications that are scheduled to be displayed in the future.
