FROM atmoz/sftp

ARG DEBIAN_FRONTEND=noninteractive
ARG SFTP_USER=foo

COPY ./Volumes/sshd_config /etc/ssh/sshd_config
COPY ./Volumes/ssh_host_rsa_key.pub /home/${SFTP_USER}/.ssh/keys/ssh_host_rsa_key.pub
