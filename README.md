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

The `DisplayStart`, `DisplayEnd`, and `Active` properties control when and if the notification should be displayed.

## Admin App

The Admin page (`/Admin`) allows you to add notifications and view or remove current and upcoming (scheduled)
notifications. Authentication is required to access the Admin page.

## API Endpoints

### GET `/health`

Returns "OK" if the API is running.

### GET `/version`

Returns the application version number.

### GET `/current`

Returns all notifications that are currently active and should be displayed based on the current date and time.

### GET `/current-as-html`

Returns all notifications that are currently active as an HTML block in one of the following formats, depending on how
many notifications are current:

```html
<div class="gaepdit-notifications">
    <div>
        <h3>Notice</h3>
        <div>Current notification</div>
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

### GET `/future`

Returns all notifications that are scheduled to be displayed in the future.
